using System.Collections;
using System.Linq;
using LastSignal.Interaction;
using LastSignal.Player;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// Phase 5 island acceptance tests. They load the real Phase 5 scene and
    /// drive the clock, weather, horror zones and wildlife agents, so the
    /// checks exercise runtime behaviour rather than serialized fields.
    /// </summary>
    public sealed class Phase5IslandPlayModeTests
    {
        const string SceneName = "Island_Phase5";

        IslandTimeOfDay clock;
        IslandWeather weather;
        WildlifeManager manager;
        GameObject player;
        CharacterRigController rig;

        [UnitySetUp]
        public IEnumerator LoadIsland()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;

            clock = Object.FindAnyObjectByType<IslandTimeOfDay>();
            weather = Object.FindAnyObjectByType<IslandWeather>();
            manager = Object.FindAnyObjectByType<WildlifeManager>();
            player = GameObject.Find("PLAYER_Island");
            rig = player != null
                ? player.GetComponentInChildren<CharacterRigController>(true)
                : null;
            Assert.IsNotNull(clock, "Phase 5 scene has no clock");
            Assert.IsNotNull(weather, "Phase 5 scene has no weather");
            Assert.IsNotNull(manager, "Phase 5 scene has no wildlife manager");
            Assert.IsNotNull(player, "Phase 5 scene has no player");
            Assert.IsNotNull(rig, "Phase 5 scene has no Rowan rig");
        }

        [UnityTest]
        public IEnumerator IslandContainsAllSpeciesAndSystems()
        {
            yield return null;

            var plants = Object.FindObjectsByType<VegetationSpecies>();
            Assert.That(plants.Length, Is.GreaterThanOrEqualTo(1600));
            Assert.That(plants.Select(p => p.SpeciesId).Distinct().Count(),
                Is.EqualTo(12));
            Assert.That(plants.Count(p => p.GetComponent<LODGroup>() != null),
                Is.EqualTo(plants.Length));

            var agents = Object.FindObjectsByType<WildlifeAgent>();
            Assert.That(agents.Length, Is.GreaterThanOrEqualTo(130));
            Assert.That(agents.Select(a => a.Profile.speciesId).Distinct().Count(),
                Is.EqualTo(8));
            Assert.That(agents.All(a => a.GetComponentInChildren<Animator>(true) != null), Is.True);

            Assert.That(Object.FindObjectsByType<HorrorAtmosphereZone>().Length, Is.EqualTo(5));
            Assert.IsNotNull(Object.FindAnyObjectByType<AmbienceDirector>());

            Assert.That(player.transform.Find("Avatar"), Is.Null);
            var controller = player.GetComponent<CharacterController>();
            Assert.That(controller.height, Is.EqualTo(1.72f).Within(0.01f));
            Assert.IsNotNull(player.GetComponent<ThirdPersonController>());
            Assert.IsNotNull(player.GetComponent<PlayerInteractionBridge>());
            Assert.IsTrue(rig.HasHandAnchors);
            Assert.That(rig.RightHandAnchorError(), Is.LessThan(0.02f));

            Assert.That(manager.TotalAgents, Is.GreaterThanOrEqualTo(130));
            Assert.That(manager.SpeciesCount, Is.EqualTo(8));
        }

        [UnityTest]
        public IEnumerator ClockCyclesThroughDayAndNightWithoutBlackout()
        {
            clock.SetPaused(true);
            foreach (float hour in new[] { 0f, 3f, 6f, 9f, 12f, 15f, 18f, 21f })
            {
                clock.SetHour(hour);
                yield return null;
                Assert.That(RenderSettings.ambientIntensity, Is.GreaterThanOrEqualTo(0.239f),
                    "Ambient floor at hour " + hour);
                float key = (clock.Sun != null ? clock.Sun.intensity : 0f) +
                            (clock.Moon != null ? clock.Moon.intensity : 0f);
                Assert.That(key, Is.GreaterThan(0.005f), "Key light at hour " + hour);
                Assert.That(RenderSettings.fog, Is.True);
                Assert.That(RenderSettings.fogDensity, Is.GreaterThan(0f));
                Assert.That(RenderSettings.fogDensity, Is.LessThan(0.01f));
            }

            clock.SetHour(12f);
            yield return null;
            Assert.That(clock.DayFactor, Is.GreaterThan(0.9f));
            Assert.That(clock.Sun.intensity, Is.GreaterThan(1.5f));

            clock.SetHour(0f);
            yield return null;
            Assert.That(clock.NightFactor, Is.GreaterThan(0.99f));
            Assert.That(clock.Sun.intensity, Is.LessThan(0.05f));
            Assert.That(clock.Moon.intensity, Is.GreaterThanOrEqualTo(0.19f));

            clock.SetHour(9.4f);
            clock.SetPaused(false);
        }

        [UnityTest]
        public IEnumerator HorrorZoneRaisesAndClearsDread()
        {
            var zones = Object.FindObjectsByType<HorrorAtmosphereZone>();
            foreach (var zone in zones) zone.Register();
            foreach (var zone in zones) zone.Evaluate(Vector3.zero, 1f);

            var target = zones.First(z => z.CanonLocation == "The Throat");
            target.Evaluate(target.transform.position, 5f);
            Assert.That(target.Weight, Is.GreaterThan(0.2f));
            Assert.That(target.LocalVolume.weight, Is.EqualTo(target.Weight).Within(0.01f));
            Assert.That(HorrorAtmosphereZone.CurrentGlobalDread,
                Is.EqualTo(target.Weight).Within(0.01f));

            foreach (var zone in zones) zone.Evaluate(Vector3.zero, 10f);
            Assert.That(target.Weight, Is.LessThanOrEqualTo(0.001f));
            Assert.That(HorrorAtmosphereZone.CurrentGlobalDread,
                Is.LessThanOrEqualTo(0.001f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator WildlifeFleesAndSleepsByActivityWindow()
        {
            var deer = Object.FindObjectsByType<WildlifeAgent>()
                .First(a => a.Profile.speciesId == "SPEC_AxisDeer_A");
            var temp = new GameObject("TEST_PlayerProbe");
            temp.transform.position = deer.transform.position -
                                      deer.transform.forward * 6f + Vector3.up;
            deer.SetPlayer(temp.transform);
            Vector3 start = deer.transform.position;
            deer.Alert(deer.transform.position - deer.transform.forward, deer.Profile);
            deer.Tick(0.5f, 12f);
            yield return null;
            Assert.That(deer.State, Is.EqualTo(WildlifeState.Flee));
            Assert.That(Vector3.Distance(start, deer.transform.position),
                Is.GreaterThan(0.01f), "Fleeing deer should move");

            var crab = Object.FindObjectsByType<WildlifeAgent>()
                .First(a => a.Profile.speciesId == "SPEC_LandCrab_A");
            temp.transform.position = new Vector3(500f, 0f, 500f);
            crab.SetPlayer(temp.transform);
            crab.Tick(0.2f, 12f);
            Assert.That(crab.IsSleeping, Is.True,
                "A nocturnal crab should sleep at noon");
            crab.Tick(20f, 22f);
            Assert.That(crab.IsSleeping, Is.False,
                "The crab should be active at night");
            Object.Destroy(temp);
        }

        [UnityTest]
        public IEnumerator RowanAnimatorPlaysCanonicalClips()
        {
            rig.PlayClip("Walk");
            Assert.That(rig.CurrentClip, Is.EqualTo("Walk"));

            rig.PlayAction("Interact", 0.5f);
            Assert.That(rig.IsActionPlaying, Is.True);
            Assert.That(rig.CurrentClip, Is.EqualTo("Interact"));

            rig.PlayClip("Run");
            Assert.That(rig.CurrentClip, Is.EqualTo("Run"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator RowanFacialRigDrivesVisemes()
        {
            var facial = Object.FindAnyObjectByType<FacialRigController>();
            Assert.IsNotNull(facial, "Scene has no FacialRigController");
            Assert.That(facial.ShapeCount, Is.EqualTo(40),
                "Facial rig should expose 40 blend shapes");
            facial.SetViseme("aa", 1f);
            Assert.That(facial.ActiveViseme, Is.EqualTo("aa"));
            Assert.That(facial.GetBlendShape("aa"), Is.EqualTo(1f).Within(0.001f));
            Assert.That(facial.GetBlendShape("oh"), Is.EqualTo(0f).Within(0.001f));
            facial.Blink(1f);
            Assert.That(facial.GetBlendShape("BlinkL"), Is.EqualTo(1f).Within(0.001f));
            facial.ClearAll();
            Assert.That(facial.ActiveViseme, Is.EqualTo("Sil"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator RowanLipSyncMapsEnergyToVisemes()
        {
            var facial = Object.FindAnyObjectByType<FacialRigController>();
            var lipSync = Object.FindAnyObjectByType<AudioLipSync>();
            Assert.IsNotNull(facial, "Scene has no FacialRigController");
            Assert.IsNotNull(lipSync, "Scene has no AudioLipSync");
            lipSync.Configure(facial, null);
            for (int i = 0; i < 12; i++) lipSync.Evaluate(0.45f, 0.45f, 0.05f);
            string viseme = facial.ActiveViseme;
            Assert.That(viseme, Is.Not.EqualTo("Sil"),
                "Audible energy should open the mouth");
            Assert.That(facial.GetBlendShape(viseme), Is.GreaterThan(0f));
            for (int i = 0; i < 20; i++) lipSync.Evaluate(0f, 0.5f, 0.05f);
            Assert.That(facial.ActiveViseme, Is.EqualTo("Sil"),
                "Silence should close the mouth");
            yield return null;
        }

        [UnityTest]
        public IEnumerator WeatherPushesFoliageGlobals()
        {
            weather.SetWeather(1.4f, 0.8f, true);
            Assert.That(weather.IsStorming, Is.True);
            Assert.That(weather.Wetness, Is.EqualTo(0.8f).Within(0.01f));
            Assert.That(Shader.GetGlobalFloat("_LS_WindMultiplier"),
                Is.EqualTo(1.4f).Within(0.01f));
            Assert.That(Shader.GetGlobalFloat("_LS_Wetness"),
                Is.EqualTo(0.8f).Within(0.01f));
            Assert.That(Shader.GetGlobalFloat("_LS_Storm"),
                Is.EqualTo(1f).Within(0.01f));

            weather.SetWeather(0.55f, 0.1f, false);
            Assert.That(weather.IsStorming, Is.False);
            Assert.That(Shader.GetGlobalFloat("_LS_Storm"),
                Is.EqualTo(0f).Within(0.01f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator WildlifeManagerIntervalsAreDistanceBanded()
        {
            yield return null;
            Assert.That(manager.GetUpdateInterval(10f), Is.EqualTo(0f));
            Assert.That(manager.GetUpdateInterval(30f), Is.EqualTo(0.08f).Within(0.001f));
            Assert.That(manager.GetUpdateInterval(60f), Is.EqualTo(0.18f).Within(0.001f));
            Assert.That(manager.GetUpdateInterval(80f), Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(manager.GetUpdateInterval(200f), Is.EqualTo(0.6f).Within(0.001f));
        }
    }
}
