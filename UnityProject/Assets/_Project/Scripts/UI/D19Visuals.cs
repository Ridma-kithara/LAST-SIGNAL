using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.UI
{
    /// <summary>
    /// Small runtime prop kit for the D19 Act I set pieces. Everything is built
    /// from Unity primitives with URP Lit materials so the content works in the
    /// existing scene without new binary assets. These are provisional set
    /// pieces, not final hero art; the D19 report says so explicitly.
    /// </summary>
    internal static class D19Visuals
    {
        private static readonly Dictionary<string, Material> Materials =
            new Dictionary<string, Material>();

        public static Material Material(string key, Color color, float smoothness = 0.25f,
            float metallic = 0f)
        {
            if (Materials.TryGetValue(key, out Material cached) && cached != null)
                return cached;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = "D19_" + key };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            Materials[key] = material;
            return material;
        }

        public static GameObject Part(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 localScale, Color color, bool solid = false,
            float smoothness = 0.25f, float metallic = 0f)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null && !solid) Object.Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = Material(name + color.ToString("F2"), color,
                    smoothness, metallic);
            return part;
        }

        public static GameObject Box(Transform parent, string name, Vector3 position,
            Vector3 size, Color color, bool solid = false)
        {
            return Part(parent, name, PrimitiveType.Cube, position, size, color, solid);
        }

        public static GameObject Cylinder(Transform parent, string name, Vector3 position,
            Vector3 size, Color color, bool solid = false)
        {
            return Part(parent, name, PrimitiveType.Cylinder, position, size, color, solid);
        }

        public static GameObject Sphere(Transform parent, string name, Vector3 position,
            Vector3 size, Color color)
        {
            return Part(parent, name, PrimitiveType.Sphere, position, size, color);
        }

        public static GameObject Plane(Transform parent, string name, Vector3 position,
            Vector3 size, Color color)
        {
            return Part(parent, name, PrimitiveType.Quad, position, size, color);
        }

        public static Light PointLight(Transform parent, string name, Vector3 position,
            Color color, float range, float intensity)
        {
            var host = new GameObject(name);
            host.transform.SetParent(parent, false);
            host.transform.localPosition = position;
            var light = host.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }

        public static Light SpotLight(Transform parent, string name, Vector3 position,
            Color color, float range, float intensity, float angle)
        {
            var host = new GameObject(name);
            host.transform.SetParent(parent, false);
            host.transform.localPosition = position;
            var light = host.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.spotAngle = angle;
            light.shadows = LightShadows.None;
            return light;
        }

        /// <summary>Flattens a prop onto the deterministic island height field.</summary>
        public static float Ground(float x, float z)
        {
            return LastSignal.World.IslandLayout.Height(x, z);
        }
    }
}
