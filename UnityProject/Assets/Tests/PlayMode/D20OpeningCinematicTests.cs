using System.Collections;
using LastSignal.Game;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// D20 opening-cinematic integration. The tests drive the shipped component
    /// on the real island scene: it must hide the HUD, lock input, run on the
    /// real camera, complete through the real restore path, mark C01 seen and
    /// leave the controller and HUD usable. They do not claim a human viewing
    /// or final rendered C01; the report records the missing cockpit and voice.
    /// </summary>
    public sealed class D20OpeningCinematicTests
    {
        const string SceneName = "Island_Phase6";
        const int TestSlot = 10;

        D20OpeningCinematic cinematic;
        ThirdPersonController motor;
        Phase6UI ui;
        CampaignStateService campaign;

        [UnitySetUp]
        public IEnumerator LoadIslandWithOpening()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.CurrentSlot = TestSlot;
            GameSession.ClearRestore();
            GameSession.PendingOpeningCinematic = true;
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);

            for (int i = 0; i < 20; i++) yield return null;

            cinematic = Object.FindAnyObjectByType<D20OpeningCinematic>();
            motor = Object.FindAnyObjectByType<ThirdPersonController>();
            ui = Object.FindAnyObjectByType<Phase6UI>();
            campaign = Object.FindAnyObjectByType<CampaignStateService>();
        }

        [TearDown]
        public void CleanUp()
        {
            GameSession.PendingOpeningCinematic = false;
            SaveGameService.Delete(TestSlot);
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 1;
        }

        [UnityTest]
        public IEnumerator D20_NewGamePlaysOpeningCinematicAndHandsBackControl()
        {
            Assert.IsNotNull(cinematic, "New Game did not install the opening cinematic.");
            Assert.IsTrue(cinematic.IsPlaying, "The opening cinematic is not playing.");
            Assert.Greater(cinematic.Elapsed, 0f, "The cinematic clock did not start.");
            Assert.IsNotNull(motor, "No player controller in the island scene.");
            Assert.IsFalse(motor.ControlEnabled,
                "Player input must be locked during the opening cinematic.");
            Assert.IsNotNull(ui, "No gameplay HUD.");
            Assert.IsTrue(ui.CinematicMode,
                "The gameplay HUD must be hidden during the opening cinematic.");
            Assert.IsFalse(GameSession.PendingOpeningCinematic,
                "The pending cinematic flag must be consumed exactly once.");

            // The real production first viewing is not skippable; the test hook
            // ends it through the same restore path without waiting 70 s.
            cinematic.CompleteForTest();

            for (int i = 0; i < 900 && cinematic != null; i++) yield return null;
            yield return null;

            Assert.IsTrue(cinematic == null,
                "The cinematic host did not finish and clean itself up.");
            Assert.IsTrue(motor.ControlEnabled, "Control was not returned to the player.");
            Assert.IsFalse(ui.CinematicMode, "The gameplay HUD was not restored.");
            Assert.IsNotNull(campaign, "No campaign state service.");
            Assert.IsTrue(campaign.HasSeenCinematic(D20OpeningCinematic.CinematicId),
                "C01 was not recorded as seen.");
            Assert.IsTrue(D20OpeningCinematic.CinematicId == "C01");
        }

        [UnityTest]
        public IEnumerator D20_OpeningCinematicDoesNotRunOnLoad()
        {
            GameSession.PendingOpeningCinematic = false;
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            for (int i = 0; i < 12; i++) yield return null;

            Assert.IsNull(Object.FindAnyObjectByType<D20OpeningCinematic>(),
                "Loading an existing campaign must not replay the opening.");
            motor = Object.FindAnyObjectByType<ThirdPersonController>();
            Assert.IsTrue(motor.ControlEnabled,
                "Loading an existing campaign must leave control enabled.");
        }
    }
}
