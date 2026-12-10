using System.Collections;
using LastSignal.Game;
using LastSignal.Menu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// B1a startup ident acceptance tests. They prove that the real boot-path
    /// startup sequence (RK VANTAGE GAMES -> NEXUS FORGE -> main menu) either
    /// honours the SkipIntros preference or runs to completion and fades the
    /// existing main menu in through its CanvasGroup.
    /// </summary>
    public sealed class StartupSequencePlayModeTests
    {
        private const string MenuScene = "MainMenu";

        private MainMenuController menu;
        private StartupSequence startup;

        [UnitySetUp]
        public IEnumerator LoadMenu()
        {
            SaveGameService.Delete(1);
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            SettingsService.ResetToDefaults();

            SceneManager.LoadScene(MenuScene, LoadSceneMode.Single);
            yield return null;
            yield return null;

            menu = Object.FindAnyObjectByType<MainMenuController>();
            startup = Object.FindAnyObjectByType<StartupSequence>();
            Assert.IsNotNull(menu, "MainMenu scene has no MainMenuController.");
            Assert.IsNotNull(startup, "MainMenu scene has no StartupSequence.");
        }

        [TearDown]
        public void CleanUp()
        {
            SaveGameService.Delete(1);
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 1;
        }

        [UnityTest]
        public IEnumerator SkipPreference_FadesMenuIn_WithoutIdents()
        {
            SettingsService.SetSkipIntrosSession(true);
            startup.Play();
            yield return null;
            yield return null;

            Assert.IsFalse(startup.IsPlaying, "SkipIntros must suppress the ident sequence.");
            Assert.IsNotNull(menu.CanvasGroup, "Menu canvas has no CanvasGroup for the ident fade.");
            Assert.That(menu.CanvasGroup.alpha, Is.GreaterThanOrEqualTo(0.99f),
                "Menu must be visible when the skip preference is set.");
        }

        [UnityTest]
        public IEnumerator Idents_RunToCompletion_AndFadeMenuIn()
        {
            SettingsService.SetSkipIntrosSession(false);
            startup.Play();
            yield return new WaitUntil(() => !startup.IsPlaying);
            yield return new WaitUntil(() => menu.CanvasGroup != null && menu.CanvasGroup.alpha > 0.99f);

            Assert.IsFalse(startup.IsPlaying, "Startup sequence did not complete.");
            Assert.That(menu.CanvasGroup.alpha, Is.GreaterThanOrEqualTo(0.99f),
                "Menu must be faded in after the second ident completes.");
        }
    }
}
