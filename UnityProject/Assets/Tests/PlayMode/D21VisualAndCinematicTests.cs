using System.Collections;
using LastSignal.Core;
using LastSignal.UI;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// D21 coverage for the reusable cinematic data/runtime and the visual
    /// foundation. These tests prove structure, guards and post-processing
    /// installation; they do not claim final AAA art, voice or the full C02
    /// presentation, which remain tracked in the D21 reports.
    /// </summary>
    public sealed class D21VisualAndCinematicTests
    {
        [TearDown]
        public void CleanUp()
        {
            D21CinematicDirector.AutoTriggerEnabled = true;
            CinematicGate.Active = false;
            if (D21CinematicPlayer.Instance != null)
                Object.Destroy(D21CinematicPlayer.Instance.gameObject);
        }

        [Test]
        public void D21_CinematicLibraryDefinesC02AndC15()
        {
            var c02 = D21CinematicLibrary.C02;
            var c15 = D21CinematicLibrary.C15;

            Assert.AreEqual("C02", c02.id);
            Assert.AreEqual("C15", c15.id);
            Assert.AreEqual(4, c02.ShotCount);
            Assert.AreEqual(2, c15.ShotCount);
            Assert.AreEqual(45f, c02.duration, 0.01f);
            Assert.AreEqual(30f, c15.duration, 0.01f);
            Assert.IsTrue(D21CinematicLibrary.IsKnown("C02"));
            Assert.IsTrue(D21CinematicLibrary.IsKnown("C15"));
            Assert.IsNull(D21CinematicLibrary.Get("C99"));
        }

        [Test]
        public void D21_CinematicShotsAreOrderedAndInsideDuration()
        {
            foreach (var clip in new[] { D21CinematicLibrary.C02, D21CinematicLibrary.C15 })
            {
                float expectedStart = 0f;
                for (int i = 0; i < clip.ShotCount; i++)
                {
                    var shot = clip.shots[i];
                    Assert.AreEqual(expectedStart, shot.start, 0.01f,
                        clip.id + " shot " + i + " start is not contiguous.");
                    Assert.Greater(shot.length, 0f, clip.id + " has a zero-length shot.");
                    Assert.IsFalse(string.IsNullOrEmpty(shot.subtitle),
                        clip.id + " shot " + i + " has no subtitle.");
                    expectedStart += shot.length;
                }
                Assert.AreEqual(clip.duration, expectedStart, 0.01f,
                    clip.id + " shot lengths do not sum to the clip duration.");
            }
        }

        [Test]
        public void D21_OpeningPreludeUsesApprovedLinesAndFullDuration()
        {
            Assert.AreEqual(10, D20OpeningCinematic.AuthoredShotCount,
                "C01 should carry the approved storm/wreck prelude plus the eight environment beats.");
            Assert.AreEqual(130f, D20OpeningCinematic.Duration, 0.01f,
                "C01 must remain the approved 2:10.");
            StringAssert.Contains("Rowan. Rowan, look at me", D20OpeningCinematic.FirstSubtitle,
                "C01 does not open with Maren's approved line from §H.1 M1.");
        }

        [Test]
        public void D21_ContinueTransitionUsesCanonicalSavedPose()
        {
            Vector3 saved = new Vector3(3f, IslandLayout.Height(3f, -58f) + 0.35f, -58f);
            D21CinematicClip clip = D21ContinueTransition.BuildClip(saved, 135f, 2);

            Assert.AreEqual("SYS_CONTINUE", clip.id);
            Assert.AreEqual(3, clip.ShotCount);
            Assert.AreEqual(8.5f, clip.duration, 0.01f);
            Assert.IsFalse(clip.recordAsSeen,
                "A system transition must not be recorded as a story cinematic.");
            StringAssert.Contains("Position restored", clip.shots[2].subtitle);
            Assert.AreEqual("WRECK COAST", clip.shots[1].title,
                "Continue should name the canonical region for the saved position.");

            Vector3 final = clip.shots[2].to;
            float horizontal = new Vector2(final.x - saved.x, final.z - saved.z).magnitude;
            Assert.AreEqual(4.4f, horizontal, 0.05f,
                "The hand-off camera must land on the third-person rig distance.");
            Assert.Greater(final.y, saved.y + 2f,
                "The hand-off camera must finish above the saved body.");
        }

        [Test]
        public void D21_VisualQualityInstallsPostProcessing()
        {
            var existing = Object.FindObjectsByType<D21VisualQuality>(
                FindObjectsInactive.Exclude);
            for (int i = 0; i < existing.Length; i++)
                Object.DestroyImmediate(existing[i].gameObject);

            var host = new GameObject("D21_TEST_VISUAL");
            try
            {
                var quality = host.AddComponent<D21VisualQuality>();
                quality.BuildForTest();
                Assert.IsNotNull(quality.Profile, "No volume profile was created.");
                Assert.IsTrue(quality.HasCoreEffects(),
                    "The core colour/bloom/vignette effects are missing.");
                Assert.IsNotNull(quality.GlobalVolume, "No global volume was installed.");
                Assert.IsTrue(quality.GlobalVolume.isGlobal, "The volume is not global.");
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void D21_PlayerRefusesToStartWhileGateIsActive()
        {
            CinematicGate.Active = true;
            var player = D21CinematicPlayer.Play(D21CinematicLibrary.C02);
            Assert.IsNull(player, "A second cinematic must not start over an active one.");
            Assert.IsNull(D21CinematicPlayer.Instance);
        }

        [Test]
        public void D21_DirectorHonoursDisabledAutoTrigger()
        {
            var host = new GameObject("D21_TEST_DIRECTOR");
            try
            {
                var director = host.AddComponent<D21CinematicDirector>();
                D21CinematicDirector.AutoTriggerEnabled = false;
                Assert.IsFalse(director.Request("C02"),
                    "The director must not request a cinematic when auto-trigger is off.");
            }
            finally
            {
                D21CinematicDirector.AutoTriggerEnabled = true;
                Object.DestroyImmediate(host);
            }
        }
    }
}
