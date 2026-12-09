using System;
using System.Collections.Generic;
using LastSignal.Data;

namespace LastSignal.UI
{
    /// <summary>
    /// Frame kinds named by Story Bible v1.5 §J.2.2. The enum is deliberately
    /// closed: the canon states there is no partial frame and no overcharge.
    /// </summary>
    public enum FrameKind
    {
        Plain = 0,
        Disclosure = 1,
        Handover = 2
    }

    /// <summary>Physical outcome tiers, Story Bible v1.5 §J.2.5 / §K.1.3.</summary>
    public enum OutcomeTier
    {
        Safe = 0,
        Strain = 1,
        Fracture = 2,
        Sealed = 3
    }

    /// <summary>
    /// Pure implementation of the frame arithmetic in Story Bible v1.5 §J.2.
    /// It is kept free of UnityEngine types so it can be unit tested and reused
    /// by both the D12 frame console and the M30 burst resolution.
    /// </summary>
    public static class FrameMath
    {
        public const int TotalMasts = 7;
        public const int BankCapacity = 130;
        public const int DemandPerDisabledMast = 10;
        public const int PlainBaseDemand = 110;
        public const int DisclosureBaseDemand = 140;

        public static int ClampDisabledMasts(int disabledMasts)
        {
            return Math.Max(0, Math.Min(TotalMasts, disabledMasts));
        }

        public static int LiveMasts(int disabledMasts)
        {
            return TotalMasts - ClampDisabledMasts(disabledMasts);
        }

        /// <summary>Frame energy demand in QU: 110 - 10d plain, 140 - 10d otherwise.</summary>
        public static int Demand(FrameKind kind, int disabledMasts)
        {
            int d = ClampDisabledMasts(disabledMasts);
            int baseDemand = kind == FrameKind.Plain
                ? PlainBaseDemand
                : DisclosureBaseDemand;
            return baseDemand - DemandPerDisabledMast * d;
        }

        /// <summary>True when the demand fits the 130 QU delivery envelope.</summary>
        public static bool IsLegal(FrameKind kind, int disabledMasts)
        {
            return Demand(kind, disabledMasts) <= BankCapacity;
        }

        /// <summary>
        /// Disclosure and handover demand 140 QU at d = 0, ten above the bank's
        /// envelope, so at least one mast must be disabled (§J.2.4).
        /// </summary>
        public static int MinimumDisabledMastsForDisclosure =>
            (DisclosureBaseDemand - BankCapacity) / DemandPerDisabledMast;

        public static OutcomeTier Tier(int liveMasts, bool counterweightArmed)
        {
            if (counterweightArmed) return OutcomeTier.Sealed;
            if (liveMasts >= 5) return OutcomeTier.Safe;
            if (liveMasts >= 3) return OutcomeTier.Strain;
            return OutcomeTier.Fracture;
        }

        public static OutcomeTier TierForDisabled(int disabledMasts, bool counterweightArmed)
        {
            return Tier(LiveMasts(disabledMasts), counterweightArmed);
        }

        public static string TierName(OutcomeTier tier)
        {
            switch (tier)
            {
                case OutcomeTier.Safe: return "SAFE";
                case OutcomeTier.Strain: return "STRAIN";
                case OutcomeTier.Fracture: return "FRACTURE";
                default: return "SEALED";
            }
        }

        public static string KindName(FrameKind kind)
        {
            switch (kind)
            {
                case FrameKind.Plain: return "PLAIN";
                case FrameKind.Disclosure: return "DISCLOSURE";
                default: return "DISCLOSURE + HANDOVER";
            }
        }

        /// <summary>
        /// The console's arithmetic line, shown instead of a greyed-out button.
        /// Example: "140 - 10 x 1 = 130 QU  <=  130 QU envelope".
        /// </summary>
        public static string ArithmeticLine(FrameKind kind, int disabledMasts)
        {
            int d = ClampDisabledMasts(disabledMasts);
            int baseDemand = kind == FrameKind.Plain
                ? PlainBaseDemand
                : DisclosureBaseDemand;
            int demand = Demand(kind, d);
            string comparison = demand <= BankCapacity ? "<=" : ">";
            return baseDemand + " - 10 x " + d + " = " + demand + " QU  " +
                   comparison + "  " + BankCapacity + " QU envelope";
        }

        /// <summary>
        /// Handover adds an authority block and evidence tag to a disclosure
        /// frame but adds no energy (§J.2.2). It still requires Full Evidence.
        /// </summary>
        public static bool HandoverAvailable(bool hasFullEvidence)
        {
            return hasFullEvidence;
        }
    }

    /// <summary>
    /// Radio tuning curve. Signal is a triangular response around the carrier,
    /// so the player can hear and see when they are close without a hidden roll.
    /// </summary>
    public static class RadioBand
    {
        public const float MinimumFrequency = 87.5f;
        public const float MaximumFrequency = 108.0f;
        public const float DefaultBandwidth = 0.55f;
        public const float LockThreshold = 0.90f;
        public const float DecodeThreshold = 0.94f;

        public static float Clamp(float frequency)
        {
            return Math.Max(MinimumFrequency,
                Math.Min(MaximumFrequency, frequency));
        }

        public static float Signal(float frequency, float carrier,
            float bandwidth = DefaultBandwidth)
        {
            float distance = Math.Abs(Clamp(frequency) - Clamp(carrier));
            if (distance >= bandwidth) return 0f;
            return 1f - distance / bandwidth;
        }

        public static bool IsLocked(float frequency, float carrier)
        {
            return Signal(frequency, carrier) >= LockThreshold;
        }

        public static bool CanDecode(float frequency, float carrier)
        {
            return Signal(frequency, carrier) >= DecodeThreshold;
        }

        public static string BandLabel(float frequency)
        {
            return Clamp(frequency).ToString("000.0") + " MHz";
        }
    }

    /// <summary>
    /// Condition evaluation shared by dialogue graphs and radio gating. Keys are
    /// resolved by the caller so the same evaluator works for campaign state,
    /// mission state and test doubles.
    /// </summary>
    public static class DialogueConditions
    {
        public static bool Evaluate(IReadOnlyList<DialogueConditionDefinition> conditions,
            Func<string, string> lookup)
        {
            if (conditions == null || conditions.Count == 0) return true;
            if (lookup == null) return false;

            for (int i = 0; i < conditions.Count; i++)
            {
                DialogueConditionDefinition condition = conditions[i];
                if (condition == null || string.IsNullOrEmpty(condition.key))
                    continue;
                string actual = lookup(condition.key) ?? "";
                if (!Compare(actual, condition.comparison, condition.value))
                    return false;
            }
            return true;
        }

        public static bool Compare(string actual, string comparison, string expected)
        {
            string mode = string.IsNullOrEmpty(comparison)
                ? "equals"
                : comparison.Trim().ToLowerInvariant();

            switch (mode)
            {
                case "notequals":
                case "not-equals":
                    return !string.Equals(actual, expected,
                        StringComparison.OrdinalIgnoreCase);
                case "atleast":
                case "at-least":
                case ">=":
                case "min":
                    return Number(actual) >= Number(expected);
                case "atmost":
                case "at-most":
                case "<=":
                case "max":
                    return Number(actual) <= Number(expected);
                case "greater":
                case ">":
                    return Number(actual) > Number(expected);
                case "less":
                case "<":
                    return Number(actual) < Number(expected);
                case "contains":
                    return actual.IndexOf(expected ?? "",
                        StringComparison.OrdinalIgnoreCase) >= 0;
                case "truthy":
                case "true":
                    return Truthy(actual);
                case "falsy":
                case "false":
                    return !Truthy(actual);
                default:
                    return string.Equals(actual, expected,
                        StringComparison.OrdinalIgnoreCase);
            }
        }

        private static bool Truthy(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            if (bool.TryParse(value, out bool parsed)) return parsed;
            if (int.TryParse(value, out int number)) return number != 0;
            return !string.Equals(value, "0", StringComparison.Ordinal) &&
                   !string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) &&
                   !string.Equals(value, "no", StringComparison.OrdinalIgnoreCase);
        }

        private static float Number(string value)
        {
            return float.TryParse(value, out float result) ? result : 0f;
        }
    }
}

namespace LastSignal.UI
{
    public enum CoreMode
    {
        Hostile = 0,
        OpenMode = 1,
        Terms = 2
    }

    public enum EndingId
    {
        Retry = 0,
        ClearSky = 1,
        BlackBox = 2,
        OpenChannel = 3,
        StandingWatch = 4
    }

    /// <summary>
    /// Deterministic ending resolution, Story Bible v1.5 §K.1.1 and §K.1.3.
    /// Order matters: Open Channel, then Standing Watch, then Black Box, then
    /// Clear Sky. A burst that did not complete returns Retry, never an ending.
    /// </summary>
    public static class EndingResolver
    {
        public static EndingId Resolve(CoreMode mode, FrameKind frame,
            bool oversight, bool fullEvidence, int disabledMasts,
            bool counterweightArmed, bool burstCompleted)
        {
            if (!burstCompleted) return EndingId.Retry;

            int d = FrameMath.ClampDisabledMasts(disabledMasts);
            bool disclosureOrHandover = frame != FrameKind.Plain;

            if (mode == CoreMode.OpenMode &&
                frame == FrameKind.Handover &&
                oversight &&
                fullEvidence &&
                d >= FrameMath.MinimumDisabledMastsForDisclosure &&
                counterweightArmed)
                return EndingId.OpenChannel;

            if (mode == CoreMode.Terms &&
                frame == FrameKind.Plain &&
                oversight)
            {
                int live = FrameMath.LiveMasts(d);
                if (live >= 5 || counterweightArmed)
                    return EndingId.StandingWatch;
            }

            if (disclosureOrHandover)
                return EndingId.BlackBox;

            return EndingId.ClearSky;
        }

        public static string Name(EndingId ending)
        {
            switch (ending)
            {
                case EndingId.ClearSky: return "CLEAR SKY";
                case EndingId.BlackBox: return "BLACK BOX";
                case EndingId.OpenChannel: return "OPEN CHANNEL";
                case EndingId.StandingWatch: return "STANDING WATCH";
                case EndingId.Retry: return "RETRY";
                default: return "UNRESOLVED";
            }
        }

        public static string Cinematic(EndingId ending)
        {
            switch (ending)
            {
                case EndingId.ClearSky: return "C11";
                case EndingId.BlackBox: return "C12";
                case EndingId.OpenChannel: return "C13";
                case EndingId.StandingWatch: return "C14";
                default: return "";
            }
        }
    }
}
