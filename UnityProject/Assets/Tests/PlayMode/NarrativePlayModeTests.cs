using System.Collections;
using LastSignal.Audio;
using LastSignal.Survival;
using LastSignal.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    public sealed class NarrativePlayModeTests
    {
        private CampaignStateService campaign;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            Time.timeScale = 1f;
            campaign = Object.FindAnyObjectByType<CampaignStateService>();
            if (campaign == null)
            {
                var host = new GameObject("TEST_CampaignState");
                campaign = host.AddComponent<CampaignStateService>();
            }
            campaign.ConfigureForTests();
            yield return null;
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            if (DialogueRunner.Instance != null) DialogueRunner.Instance.Stop();
            if (RadioSystem.Instance != null) RadioSystem.Instance.SetOpen(false);
            if (FrameConsole.Instance != null) FrameConsole.Instance.SetOpen(false);
            if (CampaignArchive.Instance != null) CampaignArchive.Instance.SetOpen(false);
        }

        [UnityTest]
        public IEnumerator DialogueRunner_PlaysSubtitlesAndRecordsChoice()
        {
            yield return null;
            DialogueRunner runner = DialogueRunner.Instance;
            Assert.IsNotNull(runner, "DialogueRunner booted");

            var graph = ScriptableObject.CreateInstance<LastSignal.Data.DialogueGraph>();
            graph.id = "TEST_DIALOGUE";
            graph.nodes.Add(new LastSignal.Data.DialogueNodeDefinition
            {
                id = "start",
                speaker = "ROWAN",
                text = "A test line.",
                choices = new System.Collections.Generic.List<
                    LastSignal.Data.DialogueChoiceDefinition>
                {
                    new LastSignal.Data.DialogueChoiceDefinition
                    {
                        id = "accept",
                        text = "Accept",
                        nextNodeId = "end",
                        effects = new System.Collections.Generic.List<
                            LastSignal.Data.DialogueEffectDefinition>
                        {
                            new LastSignal.Data.DialogueEffectDefinition
                            {
                                key = "flag:test_accepted",
                                value = "true"
                            }
                        }
                    }
                }
            });
            graph.nodes.Add(new LastSignal.Data.DialogueNodeDefinition
            {
                id = "end",
                speaker = "ROWAN",
                text = "Done."
            });

            runner.Play(graph, "start");
            yield return null;
            Assert.IsTrue(runner.IsActive, "dialogue active");
            Assert.AreEqual("A test line.", runner.CurrentNode.text);
            Assert.AreEqual(1, runner.VisibleChoiceCount);

            runner.Choose(0);
            yield return null;
            Assert.IsTrue(campaign.HasWorldFlag("test_accepted"),
                "choice effect applied");
            Assert.AreEqual("end", runner.CurrentNode.id);

            runner.Advance();
            yield return null;
            Assert.IsFalse(runner.IsActive, "graph finished");
        }

        [UnityTest]
        public IEnumerator FrameConsole_ShowsArithmeticAndGatesCommit()
        {
            yield return null;
            FrameConsole console = FrameConsole.Instance;
            Assert.IsNotNull(console, "FrameConsole booted");
            console.SetOpen(true);
            console.ApplyForTest(0, FrameKind.Disclosure, false, false, false);

            Assert.AreEqual(140, FrameMath.Demand(FrameKind.Disclosure, 0));
            Assert.IsFalse(console.CommitAvailable, "disclosure illegal at d=0");
            Assert.IsTrue(console.IsForecastOnly, "no charger link in this setup");

            console.SetDisabledMasts(1);
            Assert.AreEqual(130, FrameMath.Demand(FrameKind.Disclosure, 1));
            Assert.IsTrue(console.CommitAvailable, "disclosure legal at d=1");
            Assert.IsFalse(console.Commit(), "forecast-only cannot commit");

            console.ApplyForTest(1, FrameKind.Disclosure, true, false, true);
            Assert.IsTrue(console.Commit(), "charger-linked commit succeeds");
            Assert.AreEqual("disclosure", campaign.GetWorldState("frame.kind"));
            Assert.AreEqual("1", campaign.GetWorldState("masts.disabled"));
            Assert.AreEqual("SAFE", campaign.GetWorldState("frame.tier"));
            console.SetOpen(false);
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator RadioSystem_DecodesCanonTransmission()
        {
            yield return null;
            RadioSystem radio = RadioSystem.Instance;
            Assert.IsNotNull(radio, "RadioSystem booted");
            Assert.IsTrue(radio.DecodeById("RADIO_M1_NULL"),
                "M1 fragment is the always-available carrier");
            Assert.AreEqual("true",
                campaign.GetWorldState("radio.RADIO_M1_NULL.decoded"));
            Assert.AreEqual("RADIO_M1_NULL", radio.LastDecodedId);
            radio.CountDecodedForTest();
            Assert.GreaterOrEqual(radio.DecodedCount, 1);
        }

        [UnityTest]
        public IEnumerator CampaignArchive_LoadsAllRecords()
        {
            yield return null;
            CampaignArchive archive = CampaignArchive.Instance;
            Assert.IsNotNull(archive, "CampaignArchive booted");
            Assert.IsNotNull(archive.Manifest, "manifest loaded");
            Assert.AreEqual(31, archive.Manifest.missions.Length);
            Assert.AreEqual(10, archive.Manifest.regions.Length);
            Assert.AreEqual(18, archive.Manifest.cinematics.Length);
            Assert.AreEqual(4, archive.Manifest.endings.Length);

            archive.SetOpen(true);
            archive.SetTab(0);
            archive.Select(3);
            Assert.AreEqual(3, archive.SelectedIndex);
            archive.SetTab(3);
            Assert.AreEqual(0, archive.SelectedIndex);
            archive.SetOpen(false);
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator MissionBanner_ShowsCanonTitleCard()
        {
            yield return null;
            NarrativeRuntime runtime = NarrativeRuntime.Instance;
            Assert.IsNotNull(runtime, "NarrativeRuntime booted");
            runtime.ShowBannerForTest("MISSION M7  \u00b7  ACT II",
                "THE CUTTER", "Unlock the Field Cutter and open the jungle routes.");
            yield return new WaitForSecondsRealtime(0.6f);
            Assert.IsTrue(runtime.BannerVisible);
            StringAssert.Contains("THE CUTTER", runtime.BannerTitle);
            StringAssert.Contains("Field Cutter", runtime.BannerBody);
        }

        [UnityTest]
        public IEnumerator AudioDirector_LoadsScoreAndCueLibrary()
        {
            yield return null;
            Assert.IsNotNull(AudioDirector.Instance, "AudioDirector booted");
            var music = AudioDirector.Instance.Load("Audio/Music/MUS_Island");
            var ui = AudioDirector.Instance.Load("Audio/UI/UI_Click");
            var foley = AudioDirector.Instance.Load("Audio/Foley/FOLEY_Grass_1");
            var radio = AudioDirector.Instance.Load("Audio/Radio/RADIO_Static");
            Assert.IsNotNull(music, "island score loaded");
            Assert.IsNotNull(ui, "UI cue loaded");
            Assert.IsNotNull(foley, "footstep loaded");
            Assert.IsNotNull(radio, "radio static loaded");
            AudioDirector.PlayUi(AudioDirector.UiCue.Click);
            AudioDirector.PlayFootstep("Grass");
            AudioDirector.PlayFoley("Gear", 0.2f);
            yield return null;
        }
    }
}
