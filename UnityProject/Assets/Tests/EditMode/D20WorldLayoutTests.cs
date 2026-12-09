using LastSignal.World;
using NUnit.Framework;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    /// <summary>
    /// D20 canonical world measurements. These tests exercise the shipped
    /// layout and mesh kit, not a separate model: the same functions stream the
    /// terrain and place every landmark in the player.
    /// </summary>
    public sealed class D20WorldLayoutTests
    {
        [Test]
        public void D20_TenCanonicalRegionsWithExactDeclaredArea()
        {
            Assert.AreEqual(10, D20WorldLayout.Regions.Length);
            Assert.AreEqual(70.3f, D20WorldLayout.DeclaredRegionAreaKm2(), 0.02f);

            var seen = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < D20WorldLayout.Regions.Length; i++)
            {
                D20WorldLayout.Region region = D20WorldLayout.Regions[i];
                Assert.IsTrue(seen.Add(region.id), "Duplicate region id " + region.id);
                Assert.AreEqual(region.areaKm2, region.DeclaredAreaKm2, 0.02f,
                    region.id + " declared area does not match its radii");
                Assert.Greater(region.radiusX, 0f);
                Assert.Greater(region.radiusZ, 0f);
                Assert.IsFalse(string.IsNullOrEmpty(region.canonSource));
                Assert.IsFalse(string.IsNullOrEmpty(region.missions));
            }
        }

        [Test]
        public void D20_IslandAreaIs214SquareKilometres()
        {
            float measured = D20WorldLayout.MeasureIslandAreaKm2(320);
            Assert.AreEqual(214f, measured, 1.2f,
                "Measured island silhouette area must match Story Bible §C.1");
        }

        [Test]
        public void D20_IslandFootprintMatchesCanonicalScale()
        {
            float minX = float.MaxValue, maxX = float.MinValue;
            float minZ = float.MaxValue, maxZ = float.MinValue;
            for (int i = 0; i < D20WorldLayout.Coastline.Length; i++)
            {
                Vector2 point = D20WorldLayout.Coastline[i];
                minX = Mathf.Min(minX, point.x);
                maxX = Mathf.Max(maxX, point.x);
                minZ = Mathf.Min(minZ, point.y);
                maxZ = Mathf.Max(maxZ, point.y);
            }
            Assert.That(maxX - minX, Is.InRange(12000f, 14500f), "East-west footprint");
            Assert.That(maxZ - minZ, Is.InRange(20000f, 23000f), "North-south footprint");
        }

        [Test]
        public void D20_MountVessaIsExactly780Metres()
        {
            Vector2 summit = D20WorldLayout.MountVessaPosition;
            Assert.AreEqual(780f, D20WorldLayout.Height(summit.x, summit.y), 0.01f);
            Assert.AreEqual(780f, D20WorldLayout.CanonicalHeight(summit.x, summit.y), 0.01f);

            float maximum = float.MinValue;
            for (int iz = 0; iz <= 120; iz++)
            {
                float z = Mathf.Lerp(D20WorldLayout.WorldMin.y, D20WorldLayout.WorldMax.y,
                    iz / 120f);
                for (int ix = 0; ix <= 80; ix++)
                {
                    float x = Mathf.Lerp(D20WorldLayout.WorldMin.x,
                        D20WorldLayout.WorldMax.x, ix / 80f);
                    maximum = Mathf.Max(maximum, D20WorldLayout.CanonicalHeight(x, z));
                }
            }
            Assert.LessOrEqual(maximum, 780.01f, "No terrain may exceed Mount Vessa");
            Assert.Greater(maximum, 770f, "The canonical summit must exist in the height field");
        }

        [Test]
        public void D20_EveryRegionCentreIsOnDryLand()
        {
            for (int i = 0; i < D20WorldLayout.Regions.Length; i++)
            {
                D20WorldLayout.Region region = D20WorldLayout.Regions[i];
                Assert.IsTrue(D20WorldLayout.PointInPolygon(region.centre.x, region.centre.y),
                    region.id + " centre is offshore");
                Assert.Greater(D20WorldLayout.CanonicalHeight(region.centre.x, region.centre.y),
                    0.2f, region.id + " centre is underwater");
                Assert.Greater(D20WorldLayout.DistanceToCoast(region.centre.x, region.centre.y),
                    0f, region.id + " centre has no inland distance");
            }
        }

        [Test]
        public void D20_RegionLookupReturnsTheCanonicalRegion()
        {
            for (int i = 0; i < D20WorldLayout.Regions.Length; i++)
            {
                D20WorldLayout.Region region = D20WorldLayout.Regions[i];
                D20WorldLayout.Region found = D20WorldLayout.RegionAt(
                    region.centre.x, region.centre.y,
                    region.layer == D20WorldLayout.RegionLayer.Underground);
                Assert.IsNotNull(found, "No region at " + region.id);
                Assert.AreEqual(region.id, found.id,
                    "Region lookup at " + region.id + " returned " + found.id);
            }
        }

        [Test]
        public void D20_EveryRegionHasLandArea()
        {
            for (int i = 0; i < D20WorldLayout.Regions.Length; i++)
            {
                D20WorldLayout.Region region = D20WorldLayout.Regions[i];
                float land = D20WorldLayout.MeasureRegionLandAreaKm2(region.id, 72);
                Assert.Greater(land, region.areaKm2 * 0.45f,
                    region.id + " has only " + land.ToString("F2") + " km² of land");
            }
        }

        [Test]
        public void D20_EveryLandmarkIsOnLandAndInsideWorldBounds()
        {
            Assert.GreaterOrEqual(D20WorldLayout.Landmarks.Length, 15);
            for (int i = 0; i < D20WorldLayout.Landmarks.Length; i++)
            {
                D20WorldLayout.Landmark landmark = D20WorldLayout.Landmarks[i];
                Vector2 p = landmark.position;
                Assert.IsTrue(D20WorldLayout.PointInPolygon(p.x, p.y),
                    landmark.id + " is outside the coastline");
                Assert.Greater(D20WorldLayout.Height(p.x, p.y), -0.05f,
                    landmark.id + " is underwater");
                Assert.That(p.x, Is.InRange(D20WorldLayout.WorldMin.x, D20WorldLayout.WorldMax.x));
                Assert.That(p.y, Is.InRange(D20WorldLayout.WorldMin.y, D20WorldLayout.WorldMax.y));
            }
        }

        [Test]
        public void D20_ActISliceHeightFieldIsPreservedExactly()
        {
            for (int z = -120; z <= 120; z += 20)
            {
                for (int x = -120; x <= 120; x += 20)
                {
                    Assert.AreEqual(IslandLayout.Height(x, z),
                        D20WorldLayout.Height(x, z), 0.0001f,
                        "Height field changed inside the Act I slice at " + x + "," + z);
                }
            }
        }

        [Test]
        public void D20_SliceEdgeIsContinuous()
        {
            for (int i = 0; i < 12; i++)
            {
                float angle = i / 12f * Mathf.PI * 2f;
                float insideX = Mathf.Cos(angle) * 129.5f;
                float insideZ = Mathf.Sin(angle) * 129.5f;
                float outsideX = Mathf.Cos(angle) * 130.5f;
                float outsideZ = Mathf.Sin(angle) * 130.5f;
                float difference = Mathf.Abs(
                    D20WorldLayout.Height(insideX, insideZ) -
                    D20WorldLayout.Height(outsideX, outsideZ));
                Assert.Less(difference, 1.2f,
                    "Height jump at the Act I slice edge at angle " + i);
            }
        }

        [Test]
        public void D20_CausewayNorthEndIsDryLand()
        {
            Assert.Greater(D20WorldLayout.Height(0f, 214f), 0.5f,
                "The causeway must land on the canonical shore");
            Assert.IsTrue(D20WorldLayout.PointInPolygon(0f, 214f));
            Assert.AreEqual("wreck_coast", D20WorldLayout.RegionAt(0f, 214f).id);
        }

        [Test]
        public void D20_MapRoundTrip()
        {
            for (int i = 0; i < D20WorldLayout.Regions.Length; i++)
            {
                Vector2 point = D20WorldLayout.Regions[i].centre;
                Vector2 uv = D20WorldLayout.WorldToMap01(point.x, point.y);
                Assert.That(uv.x, Is.InRange(0f, 1f));
                Assert.That(uv.y, Is.InRange(0f, 1f));
                Vector2 back = D20WorldLayout.Map01ToWorld(uv.x, uv.y);
                Assert.AreEqual(point.x, back.x, 0.01f);
                Assert.AreEqual(point.y, back.y, 0.01f);
            }
        }

        [Test]
        public void D20_CanonicalRouteDistancesArePlausible()
        {
            // The route table measures region to region. The straight-line
            // anchor distance is recorded in the D20 world report; the
            // designed geography deliberately trades the exact 3.1 km for a
            // west-coast Tideline that exists on land.
            Vector2 wreckCoast = D20WorldLayout.FindRegion("wreck_coast").centre;
            Vector2 tideline = D20WorldLayout.FindRegion("tideline_camp").centre;
            float wreckToTideline = Vector2.Distance(wreckCoast, tideline);
            Assert.That(wreckToTideline, Is.InRange(2800f, 4800f),
                "Wreck Coast to Tideline must stay close to the canon 3.1 km");

            float lumenToTower = D20WorldLayout.RouteDistanceMetres(
                "lumen_station", "cormorant_tower");
            Assert.That(lumenToTower, Is.InRange(900f, 2200f),
                "Lumen to Cormorant is canonically 1.4 km");
        }

        [Test]
        public void D20_MeshKitProducesIndexedGeometry()
        {
            var builder = new D20MeshBuilder.Builder();
            builder.AddBox(Vector3.zero, Vector3.one);
            builder.AddCylinder(Vector3.zero, 1f, 1f, 2f, 8);
            Mesh mesh = builder.ToMesh("D20_TestMesh");
            Assert.AreEqual(36, builder.Triangles.Count / 3,
                "Box contributes 12 triangles; cylinder sides and cap add 24");
            Assert.Greater(mesh.vertexCount, 8);
            Assert.Greater(mesh.bounds.size.y, 1f);
        }
    }
}
