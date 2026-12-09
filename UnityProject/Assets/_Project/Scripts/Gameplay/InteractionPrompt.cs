using System;
using UnityEngine;

namespace LastSignal.Interaction
{
    /// <summary>
    /// Prompt data for one interaction. The prompt text is always "Verb target"
    /// (for example "Search crate"), never the generic word "Use" (C.5.2).
    /// </summary>
    [Serializable]
    public struct InteractionPrompt : IEquatable<InteractionPrompt>
    {
        [SerializeField] private string targetName;
        [SerializeField] private string verb;
        [SerializeField, Min(0f)] private float holdDuration;

        public InteractionPrompt(string targetName, string verb, float holdDuration = 0f)
        {
            this.targetName = string.IsNullOrWhiteSpace(targetName) ? string.Empty : targetName.Trim();
            this.verb = string.IsNullOrWhiteSpace(verb) ? string.Empty : verb.Trim();
            this.holdDuration = Mathf.Max(0f, holdDuration);
        }

        public string TargetName => targetName ?? string.Empty;
        public string Verb => verb ?? string.Empty;
        public float HoldDuration => holdDuration;

        /// <summary>True when both a target and a verb are present.</summary>
        public bool IsValid => !string.IsNullOrEmpty(TargetName) && !string.IsNullOrEmpty(Verb);

        /// <summary>The full prompt text, for example "Search crate".</summary>
        public string Text => IsValid ? Verb + " " + TargetName : string.Empty;

        /// <summary>True for tap interactions, false for hold interactions.</summary>
        public bool IsInstant => holdDuration <= 0f;

        public bool Equals(InteractionPrompt other)
        {
            return string.Equals(TargetName, other.TargetName, StringComparison.Ordinal)
                   && string.Equals(Verb, other.Verb, StringComparison.Ordinal)
                   && Mathf.Approximately(HoldDuration, other.HoldDuration);
        }

        public override bool Equals(object obj) => obj is InteractionPrompt other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = TargetName.GetHashCode();
                hash = (hash * 397) ^ Verb.GetHashCode();
                hash = (hash * 397) ^ HoldDuration.GetHashCode();
                return hash;
            }
        }

        public override string ToString() => Text;
    }
}
