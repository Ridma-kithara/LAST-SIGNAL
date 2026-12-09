using UnityEngine;
using UnityEngine.UI;

namespace LastSignal.Menu
{
    /// <summary>
    /// D24 animated main-menu presentation. Layers drifting fog banks,
    /// wind-driven rain, silhouetted gulls, lightning pulses, a vignette and
    /// cinematic letterbox bars over the realtime 3D island diorama built by
    /// <see cref="MenuDiorama"/>. All art is generated at runtime or comes from
    /// project-owned branding, so there is no third-party asset dependency and
    /// no per-frame allocation after boot.
    ///
    /// The island itself is a low-cost realtime diorama (height field, ocean
    /// plane, generated forest, particles), not a streamed copy of the playable
    /// island; that limitation is recorded in the D24 startup/UI report.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuCinematic : MonoBehaviour
    {
        private Image background;
        private Image logo;
        private RectTransform backgroundRect;
        private RectTransform logoRect;
        private Image flash;
        private Image vignette;
        private Image[] fog = new Image[2];
        private RectTransform[] fogRects = new RectTransform[2];
        private Image[] drops = new Image[64];
        private RectTransform[] dropRects = new RectTransform[64];
        private float[] dropSpeeds = new float[64];
        private Image[] birds = new Image[4];
        private RectTransform[] birdRects = new RectTransform[4];
        private float[] birdOffsets = new float[4];
        private Image[] bars = new Image[2];
        private RectTransform[] barRects = new RectTransform[2];
        private Vector2 canvasSize = new Vector2(1920f, 1080f);
        private Vector2 logoHome;
        private float nextLightning = 9f;
        private float flashAmount;
        private bool configured;
        private float configuredAt;
        private int lastShot = -1;
        private MenuDiorama diorama;

        public bool IsAnimated => configured && background != null;
        public MenuDiorama Diorama => diorama;
        public int RainDropCount => drops.Length;
        public int FogLayerCount => fog.Length;

        public void Configure(Transform canvasTransform, Image menuBackground, Image menuLogo)
        {
            background = menuBackground;
            logo = menuLogo;
            backgroundRect = background != null ? background.rectTransform : null;
            logoRect = logo != null ? logo.rectTransform : null;
            if (logoRect != null) logoHome = logoRect.anchoredPosition;

            var root = new GameObject("MENU_Cinematic", typeof(RectTransform));
            root.transform.SetParent(canvasTransform, false);
            var rootRect = root.GetComponent<RectTransform>();
            Stretch(rootRect);
            rootRect.SetSiblingIndex(1); // directly above the background plate

            // ---------------------------------------------------------- fog
            Sprite fogSprite = BuildFogSprite();
            for (int i = 0; i < fog.Length; i++)
            {
                var go = new GameObject("MENU_Fog_" + i, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(root.transform, false);
                var image = go.GetComponent<Image>();
                image.sprite = fogSprite;
                image.type = Image.Type.Simple;
                image.raycastTarget = false;
                image.color = new Color(0.54f, 0.68f, 0.74f, i == 0 ? 0.10f : 0.065f);
                var rect = image.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 0f);
                rect.anchorMax = new Vector2(0.5f, 0f);
                rect.pivot = new Vector2(0.5f, 0f);
                rect.sizeDelta = new Vector2(2600f, 460f);
                rect.anchoredPosition = new Vector2(0f, 40f + i * 120f);
                fog[i] = image;
                fogRects[i] = rect;
            }

            // --------------------------------------------------------- rain
            Sprite dropSprite = BuildDropSprite();
            var rainRoot = new GameObject("MENU_Rain", typeof(RectTransform));
            rainRoot.transform.SetParent(root.transform, false);
            Stretch(rainRoot.GetComponent<RectTransform>());
            for (int i = 0; i < drops.Length; i++)
            {
                var go = new GameObject("MENU_Drop", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(rainRoot.transform, false);
                var image = go.GetComponent<Image>();
                image.sprite = dropSprite;
                image.raycastTarget = false;
                image.color = new Color(0.72f, 0.82f, 0.86f, 0.16f);
                var rect = image.rectTransform;
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.sizeDelta = new Vector2(1.4f, 26f);
                rect.anchoredPosition = new Vector2(
                    Random.Range(-80f, 1960f), Random.Range(-40f, 1120f));
                drops[i] = image;
                dropRects[i] = rect;
                dropSpeeds[i] = Random.Range(360f, 820f);
            }

            // --------------------------------------------------------- birds
            Sprite birdSprite = BuildBirdSprite();
            for (int i = 0; i < birds.Length; i++)
            {
                var go = new GameObject("MENU_Gull", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(root.transform, false);
                var image = go.GetComponent<Image>();
                image.sprite = birdSprite;
                image.raycastTarget = false;
                image.color = new Color(0.08f, 0.10f, 0.11f, 0.55f);
                var rect = image.rectTransform;
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(34f, 16f);
                birdOffsets[i] = Random.Range(0f, 1900f);
                rect.anchoredPosition = new Vector2(birdOffsets[i],
                    -180f - i * 90f);
                birds[i] = image;
                birdRects[i] = rect;
            }

            // ------------------------------------------------------ vignette
            var vignetteGo = new GameObject("MENU_Vignette", typeof(RectTransform),
                typeof(Image));
            vignetteGo.transform.SetParent(root.transform, false);
            vignette = vignetteGo.GetComponent<Image>();
            vignette.sprite = BuildVignetteSprite();
            vignette.raycastTarget = false;
            vignette.color = new Color(1f, 1f, 1f, 0.78f);
            Stretch(vignette.rectTransform);

            // --------------------------------------------------- lightning
            var flashGo = new GameObject("MENU_Lightning", typeof(RectTransform),
                typeof(Image));
            flashGo.transform.SetParent(root.transform, false);
            flash = flashGo.GetComponent<Image>();
            flash.color = new Color(0.82f, 0.90f, 1f, 0f);
            flash.raycastTarget = false;
            Stretch(flash.rectTransform);

            // -------------------------------------------------- letterbox
            // The bars open from a full cinematic frame to a slim permanent
            // frame over the first seconds of the menu.
            for (int i = 0; i < bars.Length; i++)
            {
                var barGo = new GameObject("MENU_Letterbox_" + (i == 0 ? "Top" : "Bottom"),
                    typeof(RectTransform), typeof(Image));
                barGo.transform.SetParent(root.transform, false);
                var image = barGo.GetComponent<Image>();
                image.color = new Color(0.008f, 0.012f, 0.018f, 0.94f);
                image.raycastTarget = false;
                var rect = image.rectTransform;
                bool top = i == 0;
                rect.anchorMin = new Vector2(0f, top ? 1f : 0f);
                rect.anchorMax = new Vector2(1f, top ? 1f : 0f);
                rect.pivot = new Vector2(0.5f, top ? 1f : 0f);
                rect.sizeDelta = new Vector2(0f, 96f);
                rect.anchoredPosition = Vector2.zero;
                bars[i] = image;
                barRects[i] = rect;
            }

            configured = true;
            configuredAt = Time.unscaledTime;

            // Real 3D island diorama behind the atmospheric UI layers. Falls
            // back to the authored plate if the diorama cannot build.
            diorama = gameObject.AddComponent<MenuDiorama>();
            diorama.Build(canvasTransform, background);
        }

        /// <summary>
        /// Used by the evidence capture path: clears any in-flight lightning
        /// flash so a still frame is not washed out, and defers the next
        /// strike. Presentation itself keeps its normal cadence.
        /// </summary>
        public void SuppressFlash()
        {
            flashAmount = 0f;
            if (flash != null)
                flash.color = new Color(0.82f, 0.90f, 1f, 0f);
            nextLightning = Mathf.Max(nextLightning,
                Time.unscaledTime + 8f);
        }

        private void Update()
        {
            if (!configured) return;
            float t = Time.unscaledTime;
            float gust = diorama != null && diorama.Director != null &&
                         diorama.Director.HasEvaluated
                ? diorama.Director.Gust
                : 0.6f;
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                var rect = canvas.GetComponent<RectTransform>();
                if (rect != null && rect.rect.size.sqrMagnitude > 1f)
                    canvasSize = rect.rect.size;
            }

            // Cinematic push: gentle zoom + drift on the authored plate.
            if (backgroundRect != null && background != null && background.enabled)
            {
                float zoom = 1.09f + Mathf.Sin(t * 0.055f) * 0.018f;
                backgroundRect.localScale = new Vector3(zoom, zoom, 1f);
                backgroundRect.anchoredPosition = new Vector2(
                    Mathf.Sin(t * 0.041f) * 16f,
                    Mathf.Cos(t * 0.033f) * 10f);
                background.color = Color.Lerp(new Color(0.92f, 0.95f, 0.98f, 1f),
                    new Color(1f, 1f, 1f, 1f), 0.5f + 0.5f * Mathf.Sin(t * 0.08f));
            }

            // Fog banks drift at different speeds and breathe.
            for (int i = 0; i < fogRects.Length; i++)
            {
                if (fogRects[i] == null) continue;
                float dir = i == 0 ? 1f : -1f;
                float x = Mathf.Repeat(t * (i == 0 ? 11f : 7f), 3200f) - 1600f;
                fogRects[i].anchoredPosition = new Vector2(dir * x,
                    40f + i * 120f + Mathf.Sin(t * 0.2f + i) * 8f);
                fog[i].color = new Color(0.54f, 0.68f, 0.74f,
                    (i == 0 ? 0.10f : 0.065f) *
                    (0.8f + 0.2f * Mathf.Sin(t * 0.13f + i)) *
                    (0.72f + 0.52f * gust));
            }

            // Rain falls with a slight wind slant.
            for (int i = 0; i < dropRects.Length; i++)
            {
                if (dropRects[i] == null) continue;
                Vector2 p = dropRects[i].anchoredPosition;
                p.y -= dropSpeeds[i] * Time.unscaledDeltaTime;
                p.x += 46f * Time.unscaledDeltaTime;
                if (p.y < -40f)
                {
                    p.y = canvasSize.y + Random.Range(20f, 160f);
                    p.x = Random.Range(-100f, canvasSize.x + 60f);
                }
                dropRects[i].anchoredPosition = p;
            }

            // Gulls cross slowly at different heights.
            for (int i = 0; i < birdRects.Length; i++)
            {
                if (birdRects[i] == null) continue;
                float speed = 18f + i * 4f;
                float x = Mathf.Repeat(birdOffsets[i] + t * speed, canvasSize.x + 260f) - 130f;
                birdRects[i].anchoredPosition = new Vector2(x,
                    -180f - i * 90f + Mathf.Sin(t * 0.5f + i * 1.7f) * 10f);
                float flap = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(t * 2.1f + i));
                birdRects[i].localScale = new Vector3(1f, flap, 1f);
            }

            // Occasional soft lightning bloom behind the menu, with a shorter
            // accent when the camera moves into a close or high shot.
            nextLightning -= Time.unscaledDeltaTime;
            if (nextLightning <= 0f)
            {
                flashAmount = 0.5f;
                nextLightning = Random.Range(17f, 34f);
            }

            if (diorama != null && diorama.Director != null &&
                diorama.Director.HasEvaluated)
            {
                int shot = diorama.Director.CurrentShot;
                if (lastShot >= 0 && shot != lastShot &&
                    (shot == 2 || shot == 4))
                    flashAmount = Mathf.Max(flashAmount, 0.34f);
                lastShot = shot;
            }

            flashAmount = Mathf.Max(0f, flashAmount - Time.unscaledDeltaTime * 2.4f);
            if (flash != null)
                flash.color = new Color(0.82f, 0.90f, 1f, flashAmount * 0.5f);

            // Letterbox opens from a full cinematic frame to the slim
            // permanent frame during the first seconds. Measured from the
            // moment the menu was built, not from game launch, because the
            // startup sequence runs first.
            float sinceMenu = t - configuredAt;
            float open = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(sinceMenu / 2.6f));
            float barHeight = Mathf.Lerp(92f, 26f, open);
            for (int i = 0; i < barRects.Length; i++)
            {
                if (barRects[i] == null) continue;
                barRects[i].sizeDelta = new Vector2(0f, barHeight);
            }

            // Title settles in once the menu becomes visible.
            if (logoRect != null)
            {
                var menu = GetComponentInParent<MainMenuController>();
                float visible = menu != null && menu.CanvasGroup != null
                    ? Mathf.Clamp01(menu.CanvasGroup.alpha) : 1f;
                float reveal = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(visible * 1.15f - 0.1f));
                logoRect.anchoredPosition = logoHome + new Vector2(0f, (1f - reveal) * -26f);
                logo.color = new Color(1f, 1f, 1f, reveal * (0.94f + 0.06f * Mathf.Sin(t * 0.9f)));
            }
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Sprite BuildFogSprite()
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[size * size];
            var noise = new System.Random(90210);
            float seedA = noise.Next(0, 1000);
            float seedB = noise.Next(0, 1000);
            for (int y = 0; y < size; y++)
            {
                float fy = y / (float)(size - 1);
                float vertical = Mathf.Sin(fy * Mathf.PI);
                for (int x = 0; x < size; x++)
                {
                    float fx = x / (float)(size - 1);
                    float a = Mathf.PerlinNoise(seedA + fx * 3.2f, seedB + fy * 1.6f);
                    float b = Mathf.PerlinNoise(seedA + 40f + fx * 6.4f, seedB + fy * 3.1f);
                    float value = Mathf.Clamp01(a * 0.65f + b * 0.35f - 0.18f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f,
                        value * vertical * vertical);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildDropSprite()
        {
            const int w = 2, h = 32;
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float a = 1f - y / (float)(h - 1);
                for (int x = 0; x < w; x++)
                    pixels[y * w + x] = new Color(1f, 1f, 1f, a * a * 0.8f);
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, w, h),
                new Vector2(0.5f, 1f), 100f);
        }

        private static Sprite BuildBirdSprite()
        {
            const int w = 64, h = 32;
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    pixels[y * w + x] = new Color(1f, 1f, 1f, 0f);
            for (int x = 4; x < w - 4; x++)
            {
                float t = x / (float)(w - 1);
                float wing = Mathf.Abs(t - 0.5f) * 2f;
                float y = Mathf.Lerp(h * 0.72f, h * 0.30f, wing);
                int yi = Mathf.Clamp(Mathf.RoundToInt(y), 1, h - 2);
                pixels[yi * w + x] = new Color(1f, 1f, 1f, 1f);
                if (x % 3 == 0 && yi + 1 < h)
                    pixels[(yi + 1) * w + x] = new Color(1f, 1f, 1f, 0.5f);
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, w, h),
                new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildVignetteSprite()
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x / (float)(size - 1) - 0.5f) * 2f;
                    float dy = (y / (float)(size - 1) - 0.5f) * 2f;
                    float r = Mathf.Sqrt(dx * dx * 0.82f + dy * dy);
                    float a = Mathf.Clamp01((r - 0.55f) / 0.65f);
                    pixels[y * size + x] = new Color(0.01f, 0.02f, 0.03f,
                        a * a * 0.92f);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
