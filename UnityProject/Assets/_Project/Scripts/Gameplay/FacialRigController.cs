using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Player
{
    /// <summary>
    /// Drives Rowan's 40 facial blend shapes. The 15 visemes are mutually
    /// exclusive (a mouth cannot say two vowels at once); the 25 expression
    /// controls are additive and can be layered with a viseme.
    /// </summary>
    public sealed class FacialRigController : MonoBehaviour
    {
        public static readonly string[] Visemes =
        {
            "Sil", "PP", "FF", "TH", "DD", "kk", "CH", "SS", "nn", "RR",
            "aa", "E", "ih", "oh", "ou",
        };

        public static readonly string[] Expressions =
        {
            "BlinkL", "BlinkR", "BrowDownL", "BrowDownR", "BrowUpL", "BrowUpR",
            "SquintL", "SquintR", "SmileL", "SmileR", "FrownL", "FrownR",
            "CheekRaiseL", "CheekRaiseR", "NoseSneerL", "NoseSneerR",
            "LipPucker", "LipFunnel", "JawOpen", "JawLeft", "JawRight",
            "TongueUp", "EyeLookUp", "EyeLookDown", "EyeLookSide",
        };

        [SerializeField] private SkinnedMeshRenderer face;
        [SerializeField] private float blendSpeed = 18f;

        private readonly Dictionary<string, int> indices =
            new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, float> current =
            new Dictionary<string, float>(StringComparer.Ordinal);
        private readonly HashSet<string> visemeSet =
            new HashSet<string>(Visemes, StringComparer.Ordinal);
        private string activeViseme = "Sil";

        public SkinnedMeshRenderer Face => face;
        public int ShapeCount
        {
            get
            {
                EnsureCached();
                return indices.Count;
            }
        }
        public string ActiveViseme => activeViseme;

        public void Configure(GameObject root)
        {
            face = FindFace(root != null ? root.transform : transform);
            CacheShapes();
        }

        private void Awake()
        {
            if (face == null) face = FindFace(transform);
            CacheShapes();
        }

        private void EnsureCached()
        {
            if (indices.Count == 0)
            {
                if (face == null) face = FindFace(transform);
                CacheShapes();
            }
        }

        private static SkinnedMeshRenderer FindFace(Transform root)
        {
            SkinnedMeshRenderer best = null;
            int bestCount = 0;
            foreach (SkinnedMeshRenderer renderer in
                     root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                Mesh mesh = renderer.sharedMesh;
                if (mesh == null || mesh.blendShapeCount <= bestCount) continue;
                best = renderer;
                bestCount = mesh.blendShapeCount;
            }
            return best;
        }

        private void CacheShapes()
        {
            indices.Clear();
            if (face == null || face.sharedMesh == null) return;
            Mesh mesh = face.sharedMesh;
            for (int i = 0; i < mesh.blendShapeCount; i++)
                indices[mesh.GetBlendShapeName(i)] = i;
        }

        public bool HasShape(string shape)
        {
            EnsureCached();
            return indices.ContainsKey(shape);
        }

        public bool HasViseme(string viseme) => visemeSet.Contains(viseme);

        public void SetViseme(string viseme, float weight)
        {
            if (!visemeSet.Contains(viseme)) return;
            activeViseme = viseme;
            foreach (string name in Visemes)
                SetBlendShape(name, name == viseme ? Mathf.Clamp01(weight) : 0f);
        }

        public void SetExpression(string expression, float weight)
        {
            if (!indices.ContainsKey(expression)) return;
            SetBlendShape(expression, Mathf.Clamp01(weight));
        }

        public void SetBlendShape(string shape, float weight)
        {
            EnsureCached();
            if (!indices.TryGetValue(shape, out int index)) return;
            float value = Mathf.Clamp01(weight);
            current[shape] = value;
            face.SetBlendShapeWeight(index, value * 100f);
        }

        public float GetBlendShape(string shape)
        {
            return current.TryGetValue(shape, out float value) ? value : 0f;
        }

        public void ClearExpressions()
        {
            foreach (string name in Expressions) SetBlendShape(name, 0f);
        }

        public void ClearAll()
        {
            foreach (string name in Visemes) SetBlendShape(name, 0f);
            foreach (string name in Expressions) SetBlendShape(name, 0f);
            activeViseme = "Sil";
        }

        public void Blink(float weight = 1f)
        {
            SetExpression("BlinkL", weight);
            SetExpression("BlinkR", weight);
        }

        private void Update()
        {
            if (face == null) return;
            float step = Mathf.Clamp01(Time.deltaTime * blendSpeed);
            foreach (string name in Visemes)
            {
                if (name == activeViseme) continue;
                if (!current.TryGetValue(name, out float value) || value <= 0.0001f)
                    continue;
                SetBlendShape(name, Mathf.Lerp(value, 0f, step));
            }
        }
    }
}
