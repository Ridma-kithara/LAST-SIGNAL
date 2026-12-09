using System.Collections.Generic;
using LastSignal.Gameplay;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// D25 real-play gate for D12. Story Bible v1.5 §H.5 makes the quiet window
    /// a commitment: the charger is armed, a frame path is committed, the
    /// Counterweight is ordered or refused, and a final PSN message is sent or
    /// withheld. The ten D12 objective stations carry that wording; this
    /// controller stops the three decision stations from being "clicked
    /// through" without the real action.
    ///
    /// It writes only the world-state keys the shipped FrameConsole and
    /// D22EndingService already read — no new outcome is invented:
    ///   charger.armed, charger_armed, frame.committed, counterweight.armed,
    ///   psn.final_sent.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class D12GateController : MonoBehaviour
    {
        public const string MissionId = "D12";

        private readonly Dictionary<string, D23ObjectiveStation> stations =
            new Dictionary<string, D23ObjectiveStation>();
        private MissionService missions;
        private CampaignStateService campaign;

        public int WiredStations => stations.Count;
        public bool ChargerArmedSeen { get; private set; }
        public bool FrameCommittedSeen { get; private set; }
        public bool CounterweightDecidedSeen { get; private set; }
        public bool PsnDecidedSeen { get; private set; }

        private CampaignStateService Campaign =>
            campaign != null ? campaign : FindAnyObjectByType<CampaignStateService>();

        /// <summary>Wires every D12 station under this object. Idempotent.</summary>
        public void Bind(MissionService service)
        {
            missions = service;
            stations.Clear();
            D23ObjectiveStation[] found = GetComponentsInChildren<D23ObjectiveStation>(true);
            for (int i = 0; i < found.Length; i++)
            {
                D23ObjectiveStation station = found[i];
                if (station == null) continue;
                stations[station.ObjectiveId] = station;
                // D23 objective ids are namespaced by mission: the canon
                // "arm_charger" row is stored as D12_arm_charger. Matching the
                // unprefixed row name here silently disabled the whole gate.
                switch (station.ObjectiveId)
                {
                    case "D12_arm_charger":
                        station.BeforeComplete = ArmCharger;
                        break;
                    case "D12_select_frame_path":
                        station.BeforeComplete = SelectFramePath;
                        break;
                    case "D12_counterweight_decision":
                        station.BeforeComplete = DecideCounterweight;
                        break;
                    case "D12_final_psn_message":
                        station.BeforeComplete = DecidePsn;
                        break;
                }
            }
        }

        private bool ArmCharger(GameObject interactor)
        {
            CampaignStateService state = Campaign;
            state?.SetWorldState("charger.armed", "true");
            state?.SetWorldFlag("charger_armed");
            ChargerArmedSeen = true;
            GameNotifications.Show(
                "Breaker closed. The charger is armed and the bank begins to accept charge.");
            return true;
        }

        private bool SelectFramePath(GameObject interactor)
        {
            if (FrameCommitted)
            {
                FrameCommittedSeen = true;
                return true;
            }
            FrameConsole console = FrameConsole.Instance;
            if (console != null)
            {
                console.SetOpen(true);
                GameNotifications.Show(
                    "Frame console: choose a path, then press E to commit. " +
                    "Plain, Disclosure and Handover are gated by the arithmetic shown.");
            }
            return false;
        }

        private bool DecideCounterweight(GameObject interactor)
        {
            D12ChoicePanel panel = D12ChoicePanel.Instance;
            if (panel == null)
            {
                // Without the panel the beat must not silently resolve.
                GameNotifications.Show("The Counterweight order needs the decision panel.");
                return false;
            }
            D23ObjectiveStation station = null;
            stations.TryGetValue("D12_counterweight_decision", out station);
            panel.Show("COUNTERWEIGHT",
                "The Listeners' Gallery can hold the Throat, but the team has to reach it " +
                "through the Hollows. Send them now, or keep everyone at the station?",
                "Send a team to the Listeners' Gallery  (CounterweightOrdered = true)",
                "Keep everyone at the station  (CounterweightOrdered = false)",
                () => ResolveCounterweight(station, true),
                () => ResolveCounterweight(station, false));
            return false;
        }

        private void ResolveCounterweight(D23ObjectiveStation station, bool ordered)
        {
            CampaignStateService state = Campaign;
            state?.SetWorldState("counterweight.armed", ordered ? "true" : "false");
            if (ordered) state?.SetWorldFlag("counterweight_armed");
            CounterweightDecidedSeen = true;
            GameNotifications.Show(ordered
                ? "Counterweight ordered. The team moves for the Gallery."
                : "Counterweight refused. The Gallery stays empty.");
            station?.CompleteNow();
        }

        private bool DecidePsn(GameObject interactor)
        {
            D12ChoicePanel panel = D12ChoicePanel.Instance;
            if (panel == null)
            {
                GameNotifications.Show("The PSN message needs the decision panel.");
                return false;
            }
            D23ObjectiveStation station = null;
            stations.TryGetValue("D12_final_psn_message", out station);
            panel.Show("FINAL PSN MESSAGE",
                "The Public Safety Network can still hear this band. Send the final " +
                "message now, or let the window close in silence?",
                "Send the final message to the PSN  (FinalPSNMessage = true)",
                "Withhold the message  (FinalPSNMessage = false)",
                () => ResolvePsn(station, true),
                () => ResolvePsn(station, false));
            return false;
        }

        private void ResolvePsn(D23ObjectiveStation station, bool sent)
        {
            CampaignStateService state = Campaign;
            state?.SetWorldState("psn.final_sent", sent ? "true" : "false");
            if (sent) state?.SetWorldFlag("final_psn_sent");
            PsnDecidedSeen = true;
            GameNotifications.Show(sent
                ? "The final message is away. The band takes it."
                : "The message is withheld. The band closes clean.");
            station?.CompleteNow();
        }

        private bool FrameCommitted
        {
            get
            {
                CampaignStateService state = Campaign;
                return state != null &&
                       (state.GetWorldState("frame.committed") == "true" ||
                        state.HasWorldFlag("frame_committed"));
            }
        }

        private void Update()
        {
            if (missions == null || missions.ActiveMissionId != MissionId) return;
            if (!FrameCommitted) return;
            if (!stations.TryGetValue("D12_select_frame_path", out D23ObjectiveStation station) ||
                station == null || !station.isActiveAndEnabled)
                return;
            if (missions.IsObjectiveComplete(MissionId, "D12_select_frame_path")) return;
            FrameCommittedSeen = true;
            station.CompleteNow();
        }
    }
}
