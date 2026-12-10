using System.Collections;
using System.IO;
using LastSignal.Game;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.UI;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// Phase 4 boot and game-start tests. They load the real MainMenu scene,
    /// click through the same controller the player uses, and finish by loading
    /// the real island scene - so the menu is proven to reach gameplay, not just
    /// to draw buttons.
    /// </summary>
    public sealed class MenuPlayModeTests
    {
        const string MenuScene = "MainMenu";
        const string IslandScene = "Island_Phase6";
        const string EvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/Phase4";

        MainMenuController menu;

        [UnitySetUp]
        public IEnumerator LoadMenu()
        {
            DeleteAllSaves();
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            SettingsService.ResetToDefaults();

            SceneManager.LoadScene(MenuScene, LoadSceneMode.Single);
            yield return null;
            yield return null;

            menu = Object.FindAnyObjectByType<MainMenuController>();
            Assert.IsNotNull(menu, "MainMenu scene has no MainMenuController.");
            yield return null;
        }

        [TearDown]
        public void CleanUp()
        {
            DeleteAllSaves();
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            SettingsService.ResetToDefaults();
            GameSession.ClearRestore();
            GameSession.ClearContinueTransition();
            GameSession.CurrentSlot = 1;
        }

        // ------------------------------------------------------------------ boot

        [UnityTest]
        public IEnumerator Boot_MenuOffersEveryOptionAndCapturesEvidence()
        {
            Assert.IsTrue(menu.HasMenuButton("NEW GAME"), "Missing NEW GAME.");
            Assert.IsTrue(menu.HasMenuButton("CONTINUE"), "Missing CONTINUE.");
            Assert.IsTrue(menu.HasMenuButton("LOAD GAME"), "Missing LOAD GAME.");
            Assert.IsTrue(menu.HasMenuButton("SETTINGS"), "Missing SETTINGS.");
            Assert.IsTrue(menu.HasMenuButton("CREDITS"), "Missing CREDITS.");
            Assert.IsTrue(menu.HasMenuButton("QUIT"), "Missing QUIT.");

            Assert.IsFalse(menu.IsButtonEnabled("CONTINUE"),
                "CONTINUE must be disabled with no save.");
            Assert.IsFalse(menu.IsButtonEnabled("LOAD GAME"),
                "LOAD GAME must be disabled with no save.");
            Assert.IsTrue(menu.IsButtonEnabled("NEW GAME"), "NEW GAME must be enabled.");

            yield return Capture("menu_boot");

            menu.OpenSettings();
            yield return null;
            Assert.AreEqual("Settings", menu.ActiveModal, "Settings modal did not open.");
            yield return Capture("menu_settings");

            menu.CloseModal();
            yield return null;
            Assert.AreEqual("None", menu.ActiveModal, "Modal did not close.");
        }

        [UnityTest]
        public IEnumerator Settings_WriteThroughToPersistedValues()
        {
            menu.OpenSettings();
            yield return null;

            SettingsService.SetMasterVolume(0.42f);
            SettingsService.SetLookSensitivity(1.75f);
            SettingsService.SetInvertY(true);
            SettingsService.SetSkipIntrosSession(true);
            yield return null;

            Assert.That(PlayerPrefs.GetFloat("ls.settings.master"), Is.EqualTo(0.42f).Within(0.001f));
            Assert.That(PlayerPrefs.GetFloat("ls.settings.sensitivity"), Is.EqualTo(1.75f).Within(0.001f));
            Assert.AreEqual(1, PlayerPrefs.GetInt("ls.settings.inverty"));
            Assert.AreEqual(1, PlayerPrefs.GetInt("ls.settings.skipintros"));
            Assert.That(AudioListener.volume, Is.EqualTo(0.42f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator NewGame_WithoutSave_IsEnabledAndStartsIntro()
        {
            SettingsService.SetSkipIntrosSession(false);
            menu.StartNewGame();
            yield return null;

            Assert.IsNotNull(menu.ActiveIntro, "Intro did not start for a new game.");
            Assert.IsTrue(menu.ActiveIntro.IsPlaying, "Intro is not playing.");
            Assert.That(IntroSequence.CardCount, Is.GreaterThanOrEqualTo(2),
                "Intro has too few cards to be a sequence.");

            yield return new WaitForSecondsRealtime(0.6f);
            yield return Capture("menu_intro");

            menu.ActiveIntro.Skip();
            yield return null;
            yield return null;

            Assert.AreEqual(IslandScene, SceneManager.GetActiveScene().name,
                "Skipping the intro did not load the island.");

            D20OpeningCinematic opening = null;
            for (float wait = 0f; wait < 8f; wait += Time.unscaledDeltaTime)
            {
                opening = Object.FindAnyObjectByType<D20OpeningCinematic>();
                if (opening != null && opening.IsPlaying) break;
                yield return null;
            }
            Assert.IsNotNull(opening, "New game did not raise C01 after the context cards.");
            Assert.IsTrue(opening.IsPlaying, "C01 is not playing.");
            Assert.IsFalse(SaveGameService.Exists(1),
                "A save must not be written while the opening cinematic owns the camera.");

            opening.CompleteForTest();
            yield return new WaitForSecondsRealtime(2f);
            Assert.IsTrue(SaveGameService.Exists(1),
                "New game did not create slot 1 after C01 handed over control.");
        }

        [UnityTest]
        public IEnumerator NewGame_WithSkipPreference_LoadsIslandDirectly()
        {
            SettingsService.SetSkipIntrosSession(true);
            menu.StartNewGame();
            yield return null;
            yield return null;

            Assert.AreEqual(IslandScene, SceneManager.GetActiveScene().name,
                "Skip-intro preference did not bypass the intro.");
            Assert.IsNull(Object.FindAnyObjectByType<IntroSequence>(),
                "Intro object appeared despite skip preference.");
            Assert.IsTrue(SaveGameService.Exists(1), "New game did not create slot 1.");
        }

        [UnityTest]
        public IEnumerator Continue_RestoresSavedPosition()
        {
            Vector3 saved = IslandLayout.Spawn + new Vector3(2.5f, 0f, 3.5f);
            const float savedYaw = 42f;
            SaveGameService.Write(new SaveData
            {
                slot = 2,
                scene = IslandScene,
                position = saved,
                yaw = savedYaw,
                playSeconds = 125f
            });

            Assert.IsTrue(menu.LoadSlot(2), "LoadSlot refused a valid save.");
            yield return null;
            yield return null;

            Assert.AreEqual(IslandScene, SceneManager.GetActiveScene().name);
            Assert.AreEqual(2, GameSession.CurrentSlot, "Active slot did not follow the load.");

            var motor = Object.FindAnyObjectByType<ThirdPersonController>();
            Assert.IsNotNull(motor, "Island has no controller after load.");
            Assert.That(Vector3.Distance(motor.transform.position, saved), Is.LessThan(1.2f),
                "Saved position was not restored (at " + motor.transform.position + ").");
            Assert.That(Mathf.DeltaAngle(motor.transform.eulerAngles.y, savedYaw),
                Is.LessThan(2f), "Saved facing was not restored.");
        }

        [UnityTest]
        public IEnumerator ContinueAndLoad_AreEnabledOnlyWithAReadableSave()
        {
            SaveGameService.Write(new SaveData
            {
                slot = 1,
                scene = IslandScene,
                position = IslandLayout.Spawn,
                yaw = 0f,
                playSeconds = 60f
            });

            // Re-enter the menu so availability is computed from disk.
            SceneManager.LoadScene(MenuScene, LoadSceneMode.Single);
            yield return null;
            yield return null;
            menu = Object.FindAnyObjectByType<MainMenuController>();

            Assert.IsTrue(menu.IsButtonEnabled("CONTINUE"), "CONTINUE not enabled with a save.");
            Assert.IsTrue(menu.IsButtonEnabled("LOAD GAME"), "LOAD GAME not enabled with a save.");
        }

        [UnityTest]
        public IEnumerator AllSlotsFull_NewGameAsksBeforeOverwriting()
        {
            for (int slot = 1; slot <= SaveGameService.SlotCount; slot++)
            {
                SaveGameService.Write(new SaveData
                {
                    slot = slot,
                    scene = IslandScene,
                    position = IslandLayout.Spawn,
                    yaw = 0f,
                    playSeconds = slot * 60f
                });
            }

            menu.StartNewGame();
            yield return null;

            Assert.AreEqual("Overwrite", menu.ActiveModal,
                "New Game must ask which slot to overwrite when all are full.");
            Assert.AreEqual(MenuScene, SceneManager.GetActiveScene().name,
                "Menu should not have loaded the island yet.");

            SettingsService.SetSkipIntrosSession(true);
            menu.StartNewGameInSlot(2);
            yield return null;
            yield return null;

            Assert.AreEqual(IslandScene, SceneManager.GetActiveScene().name);
            Assert.IsTrue(SaveGameService.Exists(2), "Overwritten slot was not recreated.");
        }

        [UnityTest]
        public IEnumerator LogoReveal_PlaysAndSkipsWithCompletionCallback()
        {
            var go = new GameObject("LogoReveal_Test", typeof(RectTransform),
                typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            var reveal = go.AddComponent<LogoReveal>();
            bool completed = false;
            reveal.OnCompleted += () => completed = true;

            reveal.Configure(null, 0.4f);
            reveal.Play();
            yield return null;

            Assert.IsTrue(reveal.IsPlaying, "Logo reveal did not start.");
            yield return new WaitForSecondsRealtime(0.2f);
            reveal.Skip();

            Assert.IsTrue(completed, "Skip did not raise OnCompleted.");
            Assert.IsFalse(reveal.IsPlaying, "Reveal still playing after skip.");
            Object.Destroy(go);
        }

        // ---------------------------------------------------------------- helpers

        private static IEnumerator Capture(string name)
        {
            Directory.CreateDirectory(EvidenceDir);
            string path = Path.Combine(EvidenceDir, name + ".png");
            if (File.Exists(path)) File.Delete(path);

            // WaitForEndOfFrame does not fire in batch mode, so capture the
            // uGUI canvas explicitly: switch it to a screen-space camera and
            // render that camera into a texture. This is the same proven path
            // used for the island evidence shots.
            yield return null;
            yield return null;

            Canvas canvas = null;
            foreach (var candidate in Object.FindObjectsByType<Canvas>())
                if (canvas == null || candidate.sortingOrder > canvas.sortingOrder)
                    canvas = candidate;
            Assert.IsNotNull(canvas, "No canvas available to capture.");

            const int width = 1600;
            const int height = 900;
            var cameraObject = new GameObject("CAPTURE_MenuCamera", typeof(Camera));
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.01f, 0.02f, 0.03f, 1f);
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            RenderMode oldMode = canvas.renderMode;
            Camera oldCamera = canvas.worldCamera;
            float oldPlane = canvas.planeDistance;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            Canvas.ForceUpdateCanvases();

            var renderTexture = new RenderTexture(width, height, 24,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            camera.targetTexture = renderTexture;
            camera.Render();

            RenderTexture.active = renderTexture;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;
            camera.targetTexture = null;

            File.WriteAllBytes(path, texture.EncodeToPNG());

            canvas.renderMode = oldMode;
            canvas.worldCamera = oldCamera;
            canvas.planeDistance = oldPlane;

            Object.Destroy(texture);
            renderTexture.Release();
            Object.Destroy(renderTexture);
            Object.Destroy(cameraObject);
            yield return null;

            Assert.IsTrue(File.Exists(path) && new FileInfo(path).Length > 1000,
                "Screenshot was not written: " + path);
        }

        private static void DeleteAllSaves()
        {
            for (int slot = 1; slot <= SaveGameService.SlotCount; slot++)
                SaveGameService.Delete(slot);
        }
    }
}
