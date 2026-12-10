using LastSignal.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using LastSignal.Data;
using LastSignal.Menu;
using LastSignal.Survival;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastSignal.UI
{
    /// <summary>
    /// Dialogue runner and subtitle presentation for the playable build.
    ///
    /// It executes the existing <see cref="DialogueGraph"/> assets: conditions are
    /// evaluated against campaign state, choices record consequences, node effects
    /// are applied, cinematic ids are marked seen and the mission service is
    /// notified when a graph finishes. Text is presented as subtitles because this
    /// build has no recorded voice cast; nothing here claims to be a voice
    /// performance.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DialogueRunner : MonoBehaviour
    {
        public static DialogueRunner Instance { get; private set; }

        public event Action<DialogueGraph> Started;
        public event Action<DialogueGraph> Finished;
        public event Action<DialogueNodeDefinition> NodeShown;

        public bool IsActive => graph != null && !finished;
        public DialogueGraph Graph => graph;
        public DialogueNodeDefinition CurrentNode => node;
        public int VisibleChoiceCount => visibleChoices.Count;
        public string DisplayedText => bodyText != null ? bodyText.text : "";
        public bool IsTyping => typing;

        private DialogueGraph graph;
        private DialogueNodeDefinition node;
        private CampaignStateService campaign;
        private MissionService missions;
        private bool finished;
        private bool typing;
        private float typeTimer;
        private string fullText = "";
        private int revealIndex;
        private readonly List<DialogueChoiceDefinition> visibleChoices =
            new List<DialogueChoiceDefinition>();
        private readonly List<Button> choiceButtons = new List<Button>();

        private Canvas canvas;
        private CanvasGroup group;
        private RectTransform captionPanel;
        private RectTransform choicePanel;
        private Text speakerText;
        private Text bodyText;
        private Text hintText;
        private Image accentBar;
        private float visibleAlpha;

        private const float CharactersPerSecond = 58f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var host = new GameObject("SYSTEM_DialogueRunner");
            DontDestroyOnLoad(host);
            host.AddComponent<DialogueRunner>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BuildUi();
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
            LastSignal.Core.DialogueGate.Active = false;
            if (Instance == this) Instance = null;
        }

        // A dialogue must never survive a scene change, a death or a return to
        // the title: that leaves a permanent caption floating over the menu.
        private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene,
            UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            if (scene.name == "MainMenu" && IsActive)
            {
                Finish();
                SetVisible(false);
            }
        }

        private void BuildUi()
        {
            NarrativeUIKit.EnsureEventSystem();
            canvas = NarrativeUIKit.CreateCanvas(transform, "UI_Dialogue", 90);
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            choicePanel = NarrativeUIKit.CreatePanel(canvas.transform, "UI_DialogueChoices",
                new Color(0.02f, 0.05f, 0.06f, 0.96f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 372f), new Vector2(980f, 10f));
            choicePanel.pivot = new Vector2(0.5f, 0f);
            choicePanel.gameObject.SetActive(false);

            captionPanel = NarrativeUIKit.CreatePanel(canvas.transform, "UI_Subtitles",
                new Color(0.02f, 0.05f, 0.06f, 0.92f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(150f, 126f), new Vector2(1320f, 196f));
            captionPanel.pivot = new Vector2(0.5f, 0f);
            captionPanel.GetComponent<Image>().raycastTarget = false;

            accentBar = NarrativeUIKit.CreateImage(captionPanel, "Accent",
                NarrativeUIKit.Accent, new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(0f, 0f), new Vector2(4f, 0f));
            accentBar.rectTransform.pivot = new Vector2(0f, 0.5f);

            speakerText = NarrativeUIKit.CreateText(captionPanel, "Speaker",
                "ROWAN", 22, TextAnchor.UpperLeft, NarrativeUIKit.Accent);
            RectTransform speakerRect = speakerText.rectTransform;
            speakerRect.anchorMin = new Vector2(0f, 1f);
            speakerRect.anchorMax = new Vector2(1f, 1f);
            speakerRect.pivot = new Vector2(0f, 1f);
            speakerRect.offsetMin = new Vector2(30f, -46f);
            speakerRect.offsetMax = new Vector2(-24f, -14f);

            bodyText = NarrativeUIKit.CreateText(captionPanel, "Body", "", 28,
                TextAnchor.UpperLeft, NarrativeUIKit.CaptionColor);
            RectTransform bodyRect = bodyText.rectTransform;
            bodyRect.anchorMin = new Vector2(0f, 0f);
            bodyRect.anchorMax = new Vector2(1f, 1f);
            bodyRect.offsetMin = new Vector2(30f, 48f);
            bodyRect.offsetMax = new Vector2(-24f, -52f);
            bodyText.verticalOverflow = VerticalWrapMode.Truncate;

            hintText = NarrativeUIKit.CreateText(captionPanel, "Hint",
                "SPACE  CONTINUE", 15, TextAnchor.LowerRight, NarrativeUIKit.Muted);
            RectTransform hintRect = hintText.rectTransform;
            hintRect.anchorMin = new Vector2(0f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(1f, 0f);
            hintRect.offsetMin = new Vector2(20f, 12f);
            hintRect.offsetMax = new Vector2(-24f, 38f);

            SetVisible(false);
        }

        private void Update()
        {
            if (canvas == null) return;
            if (CinematicGate.Active)
            {
                visibleAlpha = 0f;
                group.alpha = 0f;
                group.blocksRaycasts = false;
                group.interactable = false;
                return;
            }
            float target = IsActive || visibleAlpha > 0f ? 1f : 0f;
            float speed = SettingsService.ReducedMotion ? 8f : 5f;
            visibleAlpha = Mathf.MoveTowards(visibleAlpha, target,
                Time.unscaledDeltaTime * speed);
            group.alpha = visibleAlpha;
            group.blocksRaycasts = IsActive;
            group.interactable = IsActive;

            if (!IsActive) return;

            PlayerSurvival player = FindAnyObjectByType<PlayerSurvival>();
            if (player != null && player.IsDead)
            {
                Finish();
                SetVisible(false);
                return;
            }

            if (typing)
            {
                typeTimer += Time.unscaledDeltaTime;
                int shouldReveal = SettingsService.ReducedMotion
                    ? fullText.Length
                    : Mathf.FloorToInt(typeTimer * CharactersPerSecond *
                        Mathf.Clamp(SettingsService.SubtitleScale, 0.8f, 1.8f));
                if (shouldReveal > revealIndex)
                {
                    revealIndex = Mathf.Min(shouldReveal, fullText.Length);
                    bodyText.text = fullText.Substring(0, revealIndex);
                }
                if (revealIndex >= fullText.Length)
                {
                    typing = false;
                    if (visibleChoices.Count == 0)
                        hintText.text = "SPACE  CONTINUE";
                    else
                        hintText.text = "1-4  CHOOSE";
                }
                if (AdvancePressed())
                {
                    typing = false;
                    revealIndex = fullText.Length;
                    bodyText.text = fullText;
                    hintText.text = visibleChoices.Count > 0
                        ? "1-4  CHOOSE"
                        : "SPACE  CONTINUE";
                }
                return;
            }

            if (visibleChoices.Count > 0)
            {
                // Space/Enter confirms the first (highlighted) option, the same
                // gesture that advances every other line. Number keys still
                // select any option directly.
                if (Input.GetKeyDown(KeyCode.Space) ||
                    Input.GetKeyDown(KeyCode.Return) ||
                    Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    Choose(0);
                    return;
                }
                for (int i = 0; i < visibleChoices.Count; i++)
                {
                    if (Input.GetKeyDown(KeyCode.Alpha1 + i) ||
                        Input.GetKeyDown(KeyCode.Keypad1 + i))
                    {
                        Choose(i);
                        return;
                    }
                }
                return;
            }

            if (AdvancePressed())
                Advance();
        }

        private static bool AdvancePressed()
        {
            if (Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter) ||
                Input.GetKeyDown(KeyCode.E) ||
                Input.GetKeyDown(KeyCode.JoystickButton0))
                return true;
            if (Input.GetMouseButtonDown(0) &&
                (EventSystem.current == null ||
                 !EventSystem.current.IsPointerOverGameObject()))
                return true;
            return false;
        }

        public void PlayById(string dialogueId)
        {
            if (string.IsNullOrEmpty(dialogueId)) return;
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();
            DialogueGraph found = null;
            if (missions != null && missions.ContentCatalog != null)
                found = missions.ContentCatalog.FindDialogue(dialogueId);
            if (found == null)
            {
                DialogueGraph[] graphs = Resources.LoadAll<DialogueGraph>(
                    "Data/Dialogue");
                for (int i = 0; i < graphs.Length; i++)
                {
                    if (graphs[i] != null && graphs[i].id == dialogueId)
                    {
                        found = graphs[i];
                        break;
                    }
                }
            }
            if (found == null)
            {
                Debug.LogWarning("[DIALOGUE] graph not found: " + dialogueId);
                return;
            }
            Play(found);
        }

        public void Play(DialogueGraph dialogue, string startNodeId = null)
        {
            if (dialogue == null || dialogue.nodes == null || dialogue.nodes.Count == 0)
            {
                Debug.LogWarning("[DIALOGUE] empty graph ignored.");
                return;
            }

            campaign = campaign != null
                ? campaign
                : FindAnyObjectByType<CampaignStateService>();
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();

            graph = dialogue;
            finished = false;
            LastSignal.Core.DialogueGate.Active = true;
            node = null;
            visibleChoices.Clear();
            SetVisible(true);

            DialogueNodeDefinition start = null;
            if (!string.IsNullOrEmpty(startNodeId))
                start = FindNode(startNodeId);
            if (start == null) start = dialogue.nodes[0];
            Started?.Invoke(graph);
            ShowNode(start);
        }

        /// <summary>One-off bark used by radio and interaction systems.</summary>
        public void PlayLine(string speaker, string text, string source = "")
        {
            var temporary = ScriptableObject.CreateInstance<DialogueGraph>();
            temporary.id = string.IsNullOrEmpty(source) ? "bark" : source;
            temporary.speakerDefault = speaker;
            temporary.nodes = new List<DialogueNodeDefinition>
            {
                new DialogueNodeDefinition
                {
                    id = "line",
                    speaker = speaker,
                    text = text ?? ""
                }
            };
            Play(temporary);
        }

        private DialogueNodeDefinition FindNode(string id)
        {
            if (graph == null || graph.nodes == null) return null;
            for (int i = 0; i < graph.nodes.Count; i++)
            {
                if (graph.nodes[i] != null && graph.nodes[i].id == id)
                    return graph.nodes[i];
            }
            return null;
        }

        private void ShowNode(DialogueNodeDefinition target)
        {
            if (target == null)
            {
                Finish();
                return;
            }

            node = target;
            if (!DialogueConditions.Evaluate(node.conditions, Resolve))
            {
                // A guarded node falls through to its next link, or ends the graph.
                DialogueNodeDefinition next = FindNode(node.nextNodeId);
                if (next != null) ShowNode(next);
                else Finish();
                return;
            }

            ApplyEffects(node.effects);
            if (!string.IsNullOrEmpty(node.cinematicId))
            {
                campaign = campaign != null
                    ? campaign
                    : FindAnyObjectByType<CampaignStateService>();
                campaign?.MarkCinematicSeen(node.cinematicId);
            }

            string speaker = string.IsNullOrEmpty(node.speaker)
                ? graph.speakerDefault
                : node.speaker;
            speakerText.text = (speaker ?? "SIGNAL").ToUpperInvariant();
            bool radio = IsRadioSpeaker(speaker);
            accentBar.color = radio ? NarrativeUIKit.Warning : NarrativeUIKit.Accent;
            speakerText.color = radio ? NarrativeUIKit.Warning : NarrativeUIKit.Accent;

            fullText = node.text ?? "";
            revealIndex = 0;
            typeTimer = 0f;
            bodyText.text = "";
            typing = SettingsService.ReducedMotion == false && fullText.Length > 0;
            if (!typing)
            {
                revealIndex = fullText.Length;
                bodyText.text = fullText;
            }

            BuildChoices();
            if (visibleChoices.Count > 0)
                hintText.text = typing ? "SPACE  REVEAL" : "1-4  CHOOSE";
            else
                hintText.text = typing ? "SPACE  REVEAL" : "SPACE  CONTINUE";

            NodeShown?.Invoke(node);
        }

        private static bool IsRadioSpeaker(string speaker)
        {
            if (string.IsNullOrEmpty(speaker)) return false;
            return speaker.IndexOf("radio", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   speaker.IndexOf("Vask", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   speaker.IndexOf("watch desk", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   speaker.IndexOf("PSN", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void BuildChoices()
        {
            visibleChoices.Clear();
            ClearChoiceButtons();
            if (node.choices == null || node.choices.Count == 0)
            {
                choicePanel.gameObject.SetActive(false);
                return;
            }

            const float rowHeight = 52f;
            const float gap = 8f;
            float height = 0f;
            int shown = 0;
            for (int i = 0; i < node.choices.Count && shown < 4; i++)
            {
                DialogueChoiceDefinition choice = node.choices[i];
                if (choice == null) continue;
                bool available = DialogueConditions.Evaluate(choice.conditions, Resolve);
                visibleChoices.Add(choice);

                float y = -12f - shown * (rowHeight + gap);
                string label = (shown + 1) + "   " + (choice.text ?? "");
                if (!available)
                    label += "      [LOCKED: " + LockReason(choice) + "]";
                Button button = NarrativeUIKit.CreateButton(choicePanel, "Choice_" + shown,
                    label, 20, new Vector2(0f, y),
                    new Vector2(0f, rowHeight), null);
                RectTransform rect = button.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(1f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.sizeDelta = new Vector2(-36f, rowHeight);
                rect.anchoredPosition = new Vector2(0f, y);
                button.interactable = available;
                if (available)
                {
                    int captured = shown;
                    button.onClick.AddListener(() => Choose(captured));
                }
                choiceButtons.Add(button);
                shown++;
                height = 12f + shown * (rowHeight + gap);
            }

            choicePanel.gameObject.SetActive(true);
            choicePanel.sizeDelta = new Vector2(980f, Mathf.Max(70f, height));
            choicePanel.anchoredPosition = new Vector2(0f,
                54f + 196f + 14f);
        }

        private string LockReason(DialogueChoiceDefinition choice)
        {
            if (choice.conditions == null) return "NOT MET";
            for (int i = 0; i < choice.conditions.Count; i++)
            {
                DialogueConditionDefinition c = choice.conditions[i];
                if (c == null) continue;
                if (!DialogueConditions.Compare(Resolve(c.key) ?? "", c.comparison, c.value))
                    return string.IsNullOrEmpty(c.key) ? "NOT MET" : c.key;
            }
            return "NOT MET";
        }

        private void ClearChoiceButtons()
        {
            for (int i = 0; i < choiceButtons.Count; i++)
            {
                if (choiceButtons[i] != null)
                    Destroy(choiceButtons[i].gameObject);
            }
            choiceButtons.Clear();
        }

        public void Advance()
        {
            if (!IsActive || node == null) return;
            if (visibleChoices.Count > 0) return;

            DialogueNodeDefinition next = FindNode(node.nextNodeId);
            if (next != null) ShowNode(next);
            else Finish();
        }

        public void Choose(int index)
        {
            if (!IsActive || index < 0 || index >= visibleChoices.Count) return;
            DialogueChoiceDefinition choice = visibleChoices[index];
            if (choice == null) return;
            if (!DialogueConditions.Evaluate(choice.conditions, Resolve)) return;

            if (choice.effects != null && choice.effects.Count > 0)
                ApplyEffects(choice.effects);
            campaign = campaign != null
                ? campaign
                : FindAnyObjectByType<CampaignStateService>();
            campaign?.RecordChoice(graph.id, node.id, choice.id, choice.nextNodeId);

            AudioCue.Ui("Confirm");
            DialogueNodeDefinition next = FindNode(choice.nextNodeId);
            if (next != null) ShowNode(next);
            else Finish();
        }

        public void Stop()
        {
            if (!IsActive) return;
            Finish();
        }

        private void Finish()
        {
            if (finished) return;
            finished = true;
            DialogueGraph completed = graph;
            node = null;
            visibleChoices.Clear();
            ClearChoiceButtons();
            choicePanel.gameObject.SetActive(false);
            graph = null;
            LastSignal.Core.DialogueGate.Active = false;
            SetVisible(false);
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();
            if (completed != null && !string.IsNullOrEmpty(completed.id))
                missions?.NotifyDialogue(completed.id);
            Finished?.Invoke(completed);
        }

        private void SetVisible(bool visible)
        {
            visibleAlpha = visible ? 1f : 0f;
            if (group != null) group.alpha = visibleAlpha;
            if (captionPanel != null) captionPanel.gameObject.SetActive(true);
            if (choicePanel != null) choicePanel.gameObject.SetActive(false);
        }

        private string Resolve(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            campaign = campaign != null
                ? campaign
                : FindAnyObjectByType<CampaignStateService>();
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();

            int colon = key.IndexOf(':');
            string prefix = colon > 0 ? key.Substring(0, colon) : key;
            string rest = colon > 0 ? key.Substring(colon + 1) : "";

            switch (prefix)
            {
                case "flag":
                    return campaign != null && campaign.HasWorldFlag(rest) ? "true" : "false";
                case "trust":
                    return campaign != null ? campaign.GetTrust(rest).ToString() : "0";
                case "relationship":
                    return campaign != null ? campaign.GetRelationship(rest).ToString() : "0";
                case "state":
                    return campaign != null ? campaign.GetWorldState(rest) ?? "" : "";
                case "npc":
                    return campaign != null ? campaign.GetNpcState(rest) ?? "" : "";
                case "choice":
                    return campaign != null && campaign.HasChosen(graph != null ? graph.id : "",
                        rest) ? "true" : "false";
                case "mission":
                    if (missions == null) return "false";
                    if (rest == "active")
                        return missions.ActiveMissionId ?? "";
                    return missions.CompletedMissions.Contains(rest) ? "true" : "false";
                case "objective":
                {
                    if (missions == null) return "false";
                    int split = rest.IndexOf(':');
                    string missionId = split > 0 ? rest.Substring(0, split) : rest;
                    string objectiveId = split > 0 ? rest.Substring(split + 1) : "";
                    return missions.IsObjectiveComplete(missionId, objectiveId)
                        ? "true"
                        : "false";
                }
                case "masts":
                {
                    FrameKind kind = FrameKind.Plain;
                    if (campaign != null && campaign.GetWorldState("frame.kind") == "disclosure")
                        kind = FrameKind.Disclosure;
                    int disabled = 0;
                    int.TryParse(campaign != null
                        ? campaign.GetWorldState("masts.disabled")
                        : "0", out disabled);
                    return kind == FrameKind.Plain
                        ? FrameMath.Demand(kind, disabled).ToString()
                        : FrameMath.Demand(kind, disabled).ToString();
                }
                case "counterweight":
                    return campaign != null &&
                           campaign.GetWorldState("counterweight.armed") == "true"
                        ? "true"
                        : "false";
                default:
                    if (campaign == null) return "";
                    if (campaign.HasWorldFlag(key)) return "true";
                    return campaign.GetWorldState(key) ?? "";
            }
        }

        private void ApplyEffects(List<DialogueEffectDefinition> effects)
        {
            if (effects == null) return;
            campaign = campaign != null
                ? campaign
                : FindAnyObjectByType<CampaignStateService>();
            missions = missions != null ? missions : FindAnyObjectByType<MissionService>();

            for (int i = 0; i < effects.Count; i++)
            {
                DialogueEffectDefinition effect = effects[i];
                if (effect == null || string.IsNullOrEmpty(effect.key)) continue;
                string key = effect.key;
                string value = effect.value ?? "";
                int colon = key.IndexOf(':');
                string prefix = colon > 0 ? key.Substring(0, colon) : key;
                string rest = colon > 0 ? key.Substring(colon + 1) : "";

                switch (prefix)
                {
                    case "flag":
                        if (Truthy(value)) campaign?.SetWorldFlag(rest);
                        else campaign?.ClearWorldFlag(rest);
                        break;
                    case "trust":
                        if (int.TryParse(value, out int trust)) campaign?.AddTrust(rest, trust);
                        break;
                    case "relationship":
                        if (int.TryParse(value, out int relation))
                            campaign?.SetRelationship(rest, relation);
                        break;
                    case "state":
                        campaign?.SetWorldState(rest, value);
                        break;
                    case "npc":
                        campaign?.SetNpcState(rest, value);
                        break;
                    case "ending":
                        campaign?.UnlockEnding(rest, value);
                        break;
                    case "cinematic":
                        campaign?.MarkCinematicSeen(rest);
                        break;
                    case "mission":
                        missions?.NotifyEvent(rest);
                        break;
                    default:
                        campaign?.SetWorldState(key, value);
                        break;
                }
            }
        }

        private static bool Truthy(string value)
        {
            if (string.IsNullOrEmpty(value)) return true;
            return DialogueConditions.Compare(value, "truthy", "");
        }
    }
}
