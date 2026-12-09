using System.Collections.Generic;
using LastSignal.Data;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// Runtime dialogue graphs for the D19 Act I camp characters. The graphs are
    /// built in code because the Phase 6 scene is binary-authored and the D19
    /// batch must not rewrite scene assets. Text is drawn from Story Bible v1.5
    /// §H.1 M5/M6 and presented as subtitles; this build has no recorded voice
    /// cast, so nothing here is a voice performance.
    /// </summary>
    public static class CampaignDialogueLibrary
    {
        private static readonly Dictionary<string, DialogueGraph> Graphs =
            new Dictionary<string, DialogueGraph>();

        public static string EntryFor(string npcId)
        {
            switch (npcId)
            {
                case "nuwan": return "nuwan_01";
                case "miri": return "miri_01";
                case "isha": return "isha_01";
                case "bram": return "bram_01";
                case "relay": return "relay_01";
                default: return "";
            }
        }

        public static DialogueGraph ForNpc(string npcId)
        {
            if (string.IsNullOrEmpty(npcId)) return null;
            if (Graphs.TryGetValue(npcId, out DialogueGraph cached) && cached != null)
                return cached;

            DialogueGraph graph = Build(npcId);
            if (graph != null) Graphs[npcId] = graph;
            return graph;
        }

        private static DialogueGraph Build(string npcId)
        {
            switch (npcId)
            {
                case "nuwan": return Nuwan();
                case "miri": return Miri();
                case "isha": return Isha();
                case "bram": return Bram();
                default: return null;
            }
        }

        private static DialogueGraph Nuwan()
        {
            DialogueGraph graph = Dialogue("DLG_D19_NUWAN", "Nuwan",
                "Story Bible v1.5 §H.1 M5");

            DialogueNodeDefinition first = Node("nuwan_01", "Nuwan",
                "You want the map. Everyone wants the map. First you fix the water. " +
                "Then we eat. Then we talk about maps.", "nuwan_02");
            DialogueNodeDefinition second = Node("nuwan_02", "Rowan",
                "I'm looking for my sister. Noor Hale. She came here two years ago.",
                "nuwan_03");
            DialogueNodeDefinition third = Node("nuwan_03", "Nuwan",
                "I know who she was. I know what she was doing. That is why I am still " +
                "deciding whether to help you.", "nuwan_04");
            DialogueNodeDefinition fourth = Node("nuwan_04", "Nuwan",
                "The island goes quiet when ships go missing. Quiet like a held breath. " +
                "You want to know why? So do I.", "");
            fourth.choices.Add(Choice("nuwan_truth", "Tell him the truth",
                "nuwan_truth_end",
                Effect("trust:driftward", "10"),
                Effect("flag:m5_told_truth", "true"),
                Effect("mission:nuwan_trust", "true")));
            fourth.choices.Add(Choice("nuwan_lie", "Repeat the survey-contract lie",
                "nuwan_lie_end",
                Effect("trust:driftward", "-5"),
                Effect("flag:m5_told_truth", "false"),
                Effect("mission:nuwan_trust", "true")));

            graph.nodes.Add(first);
            graph.nodes.Add(second);
            graph.nodes.Add(third);
            graph.nodes.Add(fourth);
            graph.nodes.Add(Node("nuwan_truth_end", "Nuwan",
                "Then we understand each other. Fix the relay on the ridge and you will " +
                "have your map. And maybe you will have an answer.", ""));
            graph.nodes.Add(Node("nuwan_lie_end", "Nuwan",
                "A survey contract. Of course. The map is under the table. Do not make me " +
                "regret the paper.", ""));
            return graph;
        }

        private static DialogueGraph Miri()
        {
            DialogueGraph graph = Dialogue("DLG_D19_MIRI", "Miri",
                "Story Bible v1.5 §H.1 M5");
            DialogueNodeDefinition first = Node("miri_01", "Miri",
                "Sit. Drink. You're not useful to anyone dehydrated.", "miri_02");
            DialogueNodeDefinition second = Node("miri_02", "Miri",
                "If you brought anything for the clinic, put it on the table. Do not hand " +
                "it to me like a medal.", "");
            second.effects.Add(Effect("mission:medicine_delivered", "true"));
            second.effects.Add(Effect("flag:m5_helped_miri", "true"));
            graph.nodes.Add(first);
            graph.nodes.Add(second);
            return graph;
        }

        private static DialogueGraph Isha()
        {
            DialogueGraph graph = Dialogue("DLG_D19_ISHA", "Isha",
                "Story Bible v1.5 §H.1 M5");
            graph.nodes.Add(Node("isha_01", "Isha",
                "He likes you. That's not the same as trusting you. Fix the collector before " +
                "you ask for anything.", ""));
            return graph;
        }

        private static DialogueGraph Bram()
        {
            DialogueGraph graph = Dialogue("DLG_D19_BRAM", "Bram",
                "Story Bible v1.5 §H.1 M5");
            graph.nodes.Add(Node("bram_01", "Bram",
                "Missing wall is by the kitchen. Fourth photograph from the left. You will " +
                "know it when you see it.", ""));
            return graph;
        }

        private static DialogueGraph Dialogue(string id, string speaker, string source)
        {
            DialogueGraph graph = ScriptableObject.CreateInstance<DialogueGraph>();
            graph.name = id;
            graph.id = id;
            graph.speakerDefault = speaker;
            graph.canonSource = source;
            graph.nodes = new List<DialogueNodeDefinition>();
            return graph;
        }

        private static DialogueNodeDefinition Node(string id, string speaker, string text,
            string nextNodeId)
        {
            return new DialogueNodeDefinition
            {
                id = id,
                speaker = speaker,
                text = text,
                nextNodeId = nextNodeId,
                cinematicId = "",
                choices = new List<DialogueChoiceDefinition>(),
                conditions = new List<DialogueConditionDefinition>(),
                effects = new List<DialogueEffectDefinition>()
            };
        }

        private static DialogueChoiceDefinition Choice(string id, string text,
            string nextNodeId, params DialogueEffectDefinition[] effects)
        {
            var choice = new DialogueChoiceDefinition
            {
                id = id,
                text = text,
                nextNodeId = nextNodeId,
                conditions = new List<DialogueConditionDefinition>(),
                effects = new List<DialogueEffectDefinition>()
            };
            choice.effects.AddRange(effects);
            return choice;
        }

        private static DialogueEffectDefinition Effect(string key, string value)
        {
            return new DialogueEffectDefinition { key = key, value = value };
        }
    }
}
