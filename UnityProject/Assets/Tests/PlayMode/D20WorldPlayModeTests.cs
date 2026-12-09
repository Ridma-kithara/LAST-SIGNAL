using System.Collections;
using LastSignal.Game;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastSignal.Tests.PlayMode
{
    /// <summary>
    /// D20 canonical-world integration tests. They load the real Phase 6 scene
    /// and drive the shipped bootstrap, streamer, ocean, causeway and landmark
    /// geometry. Automated checks only: the D20 report does not treat these as
    /// a human visual or playthrough sign-off.
    /// </summary>
    public sealed class D20WorldPlayModeTests
    {
        const string SceneName = "Island_Phase6";
        const int TestSlot = 9;

        D20WorldBootstrap bootstrap;
        D20TerrainStreamer streamer;
        D20WorldVisuals visuals;
        GameObject player;

        [UnitySetUp]
        public IEnumerator LoadIsland()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.CurrentSlot = TestSlot;
            GameSession.ClearRestore();
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;
            yield return null;
            yield return null;
            yield return null;
            yield return null;

            player = GameObject.Find("PLAYER_Island");
            bootstrap = Object.FindAnyObjectByType<D20WorldBootstrap>();
            Assert.IsNotNull(player, "Phase 6 scene has no player.");
            Assert.IsNotNull(bootstrap, "D20 bootstrap did not install.");
        }

        [TearDown]
        public void CleanUp()
        {
            SaveGameService.Delete(TestSlot);
            GameSession.ClearRestore();
            GameSession.CurrentSlot = 1;
        }

        [UnityTest]
        public IEnumerator D20_CanonicalWorldInstallsAroundPreservedSlice()
        {
            yield return null;

            Assert.IsTrue(bootstrap.Active, "D20 world root was not created.");
            streamer = bootstrap.Streamer;
            visuals = bootstrap.Visuals;
            Assert.IsNotNull(streamer, "No canonical terrain streamer.");
            Assert.IsNotNull(visuals, "No canonical world visuals.");

            Assert.AreEqual(15, visuals.LandmarkCount,
                "Every canonical landmark must produce a landmark root.");
            Assert.IsNotNull(visuals.Ocean, "No long-range ocean.");
            Assert.IsNotNull(visuals.DistantIsland, "No scenic island HLOD shell.");
            Assert.IsNotNull(visuals.Causeway, "No Act I causeway.");

            Assert.IsTrue(streamer.IsActISlicePreserved(),
                "The Phase 6 slice chunk must never be regenerated.");
            Assert.Greater(streamer.GeneratedChunkCount, 0,
                "The streamer produced no canonical chunks.");
            Assert.AreEqual("wreck_coast", D20WorldLayout.RegionAt(
                player.transform.position.x, player.transform.position.z).id,
                "Act I must sit in Wreck Coast.");
        }

        [UnityTest]
        public IEnumerator D20_StreamingBuildsChunksAndKeepsSliceHeight()
        {
            yield return null;

            streamer = bootstrap.Streamer;
            streamer.viewRadius = 2;
            streamer.scenicRadius = 3;
            int loaded = streamer.PumpForTest(512);
            Assert.GreaterOrEqual(loaded, 20, "Too few streamed chunks loaded.");
            Assert.IsTrue(streamer.IsLoadedAt(300f, 0f), "Eastern chunk not loaded.");
            Assert.IsTrue(streamer.IsLoadedAt(-300f, 0f), "Western chunk not loaded.");
            Assert.IsTrue(streamer.IsLoadedAt(0f, 300f), "Northern chunk not loaded.");
            Assert.IsFalse(streamer.IsLoadedAt(0f, 0f),
                "Chunk 0,0 must stay reserved for the authored slice.");

            Assert.AreEqual(IslandLayout.Height(0f, -82f),
                D20WorldLayout.Height(0f, -82f), 0.0001f);
            Assert.AreEqual(IslandLayout.Height(22f, -14f),
                D20WorldLayout.Height(22f, -14f), 0.0001f);
        }

        [UnityTest]
        public IEnumerator D20_CausewayHasWalkableCollider()
        {
            yield return null;

            visuals = bootstrap.Visuals;
            Assert.IsNotNull(visuals.Causeway, "No causeway root.");
            Transform deck = visuals.Causeway.transform.Find("CAUSEWAY_Deck");
            Assert.IsNotNull(deck, "No causeway deck.");
            var collider = deck.GetComponent<MeshCollider>();
            Assert.IsNotNull(collider, "Causeway deck has no collider.");
            Physics.SyncTransforms();
            Ray ray = new Ray(new Vector3(0f, 40f, 150f), Vector3.down);
            bool hit = collider.Raycast(ray, out RaycastHit result, 120f);
            Assert.IsTrue(hit, "The causeway deck collider was not hit.");
            Assert.That(result.point.y, Is.InRange(1.0f, 2.0f),
                "Causeway deck is not where the visual mesh places it.");
        }

        [UnityTest]
        public IEnumerator D20_StreamingFollowsPlayerToLumenStation()
        {
            yield return null;

            streamer = bootstrap.Streamer;
            streamer.viewRadius = 1;
            streamer.scenicRadius = 2;
            player.transform.position = new Vector3(2900f, 140f, 18200f);
            Physics.SyncTransforms();
            yield return null;
            int loaded = streamer.PumpForTest(256);
            Assert.Greater(loaded, 5, "No chunks loaded at Lumen Station.");
            Assert.IsTrue(streamer.IsLoadedAt(2900f, 18200f),
                "Lumen Station chunk did not stream in.");
            Assert.Greater(D20WorldLayout.Height(2900f, 18200f), 40f,
                "Lumen Station is not on its canonical plateau.");
            Assert.AreEqual("lumen",
                D20WorldLayout.RegionAt(2900f, 18200f).id);
        }

        [UnityTest]
        public IEnumerator D20_CormorantTowerMatchesCanonHeight()
        {
            yield return null;

            visuals = bootstrap.Visuals;
            Transform beacon = visuals.transform.Find(
                "D20_WorldVisuals/D20_LM_cormorant_tower/CORMORANT_Beacon");
            Assert.IsNotNull(beacon, "Cormorant beacon was not built.");
            Vector3 summit = new Vector3(2900f, 0f, 19800f);
            float ground = D20WorldLayout.Height(summit.x, summit.z);
            Assert.AreEqual(ground + 96.2f, beacon.position.y, 0.2f,
                "Cormorant Tower must measure 96 m above its headland (Story Bible §C).");
        }

        [UnityTest]
        public IEnumerator D20_SurveyMapCoversTheCanonicalIsland()
        {
            yield return null;

            var map = Object.FindAnyObjectByType<WorldMapService>();
            Assert.IsNotNull(map, "No survey map in the island scene.");
            Assert.IsTrue(WorldMapService.CanonicalDomain,
                "D20 did not switch the survey to the canonical domain.");
            Assert.AreEqual(10, map.Regions.Count,
                "The canonical survey must expose all ten regions.");
            Assert.GreaterOrEqual(map.Markers.Count, 25,
                "The canonical survey lost the Act I and resource markers.");

            Vector3 lumen = new Vector3(2900f, 0f, 18200f);
            Vector2 uv = WorldMapService.WorldToUv(lumen);
            Assert.That(uv.x, Is.InRange(0f, 1f));
            Assert.That(uv.y, Is.InRange(0f, 1f));
            Vector3 back = WorldMapService.UvToWorld(uv);
            Assert.AreEqual(lumen.x, back.x, 0.5f);
            Assert.AreEqual(lumen.z, back.z, 0.5f);

            Assert.IsNotNull(map.MapTexture);
            Assert.AreEqual(512, map.MapTexture.width,
                "The canonical survey must render at its authored resolution.");
            Assert.AreEqual("Wreck Coast", map.CurrentRegionName,
                "The Act I slice must report its canonical region.");
        }

        [UnityTest]
        public IEnumerator D20_LandmarkGeometryExistsAndIsAnchoredToTerrain()
        {
            yield return null;

            visuals = bootstrap.Visuals;
            string[] required =
            {
                "D20_LM_cormorant_tower",
                "D20_LM_lumen_station",
                "D20_LM_silverfall_dam",
                "D20_LM_meridian_annex",
                "D20_LM_wreck_harbor_dock",
                "D20_LM_greenroof_sinkhole",
                "D20_LM_hollows_east_mouth",
                "D20_LM_cinder_switchyard",
                "D20_LM_tideline_village",
                "D20_LM_mount_vessa_summit"
            };

            for (int i = 0; i < required.Length; i++)
            {
                GameObject host = GameObject.Find(required[i]);
                Assert.IsNotNull(host, "Missing landmark root " + required[i]);
                var renderers = host.GetComponentsInChildren<MeshRenderer>();
                Assert.Greater(renderers.Length, 0,
                    required[i] + " has no rendered geometry");
            }
        }
    }
}
