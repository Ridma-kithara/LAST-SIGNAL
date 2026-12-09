using System;
using System.IO;
using LastSignal.Data;
using LastSignal.UI;
using NUnit.Framework;
using UnityEngine;

namespace LastSignal.Tests.EditMode
{
    public sealed class NarrativeSystemsTests
    {
        // ---------------------------------------------------------- frame math

        [Test]
        public void FrameDemand_MatchesCanonTable()
        {
            int[] plain = { 110, 100, 90, 80, 70, 60, 50, 40 };
            int[] disclosure = { 140, 130, 120, 110, 100, 90, 80, 70 };
            for (int d = 0; d <= 7; d++)
            {
                Assert.AreEqual(plain[d], FrameMath.Demand(FrameKind.Plain, d),
                    "plain demand at d=" + d);
                Assert.AreEqual(disclosure[d],
                    FrameMath.Demand(FrameKind.Disclosure, d),
                    "disclosure demand at d=" + d);
                Assert.AreEqual(disclosure[d],
                    FrameMath.Demand(FrameKind.Handover, d),
                    "handover demand at d=" + d);
            }
        }

        [Test]
        public void DisclosureGate_RequiresAtLeastOneDisabledMast()
        {
            Assert.IsFalse(FrameMath.IsLegal(FrameKind.Disclosure, 0));
            Assert.IsTrue(FrameMath.IsLegal(FrameKind.Disclosure, 1));
            Assert.IsTrue(FrameMath.IsLegal(FrameKind.Plain, 0));
            Assert.AreEqual(1, FrameMath.MinimumDisabledMastsForDisclosure);
            Assert.AreEqual(130, FrameMath.Demand(FrameKind.Disclosure, 1));
        }

        [Test]
        public void OutcomeTier_MatchesCanonAndCounterweightOverride()
        {
            Assert.AreEqual(OutcomeTier.Safe, FrameMath.Tier(7, false));
            Assert.AreEqual(OutcomeTier.Safe, FrameMath.Tier(5, false));
            Assert.AreEqual(OutcomeTier.Strain, FrameMath.Tier(4, false));
            Assert.AreEqual(OutcomeTier.Strain, FrameMath.Tier(3, false));
            Assert.AreEqual(OutcomeTier.Fracture, FrameMath.Tier(2, false));
            Assert.AreEqual(OutcomeTier.Fracture, FrameMath.Tier(0, false));
            Assert.AreEqual(OutcomeTier.Sealed, FrameMath.Tier(7, true));
            Assert.AreEqual(OutcomeTier.Sealed, FrameMath.Tier(0, true));
        }

        [Test]
        public void ArithmeticLine_ShowsGateReason()
        {
            StringAssert.Contains("140 - 10 x 0 = 140 QU  >  130 QU envelope",
                FrameMath.ArithmeticLine(FrameKind.Disclosure, 0));
            StringAssert.Contains("140 - 10 x 1 = 130 QU  <=  130 QU envelope",
                FrameMath.ArithmeticLine(FrameKind.Disclosure, 1));
        }

        // -------------------------------------------------------- end resolver

        [Test]
        public void EndingResolver_ResolvesCanonOrder()
        {
            Assert.AreEqual(EndingId.OpenChannel, EndingResolver.Resolve(
                CoreMode.OpenMode, FrameKind.Handover, true, true, 1, true, true));
            Assert.AreEqual(EndingId.StandingWatch, EndingResolver.Resolve(
                CoreMode.Terms, FrameKind.Plain, true, false, 2, false, true));
            Assert.AreEqual(EndingId.BlackBox, EndingResolver.Resolve(
                CoreMode.Hostile, FrameKind.Disclosure, false, false, 1, false, true));
            Assert.AreEqual(EndingId.ClearSky, EndingResolver.Resolve(
                CoreMode.Hostile, FrameKind.Plain, false, false, 0, false, true));
        }

        [Test]
        public void EndingResolver_OpenChannelGatesFallThrough()
        {
            // d = 0 makes the handover frame illegal, so it cannot be Open Channel.
            Assert.AreEqual(EndingId.BlackBox, EndingResolver.Resolve(
                CoreMode.OpenMode, FrameKind.Handover, true, true, 0, true, true));
            // No Full Evidence means no lawful handover.
            Assert.AreEqual(EndingId.BlackBox, EndingResolver.Resolve(
                CoreMode.OpenMode, FrameKind.Handover, true, false, 2, true, true));
            // No Counterweight means the Throat cannot be sealed for the handshake.
            Assert.AreEqual(EndingId.BlackBox, EndingResolver.Resolve(
                CoreMode.OpenMode, FrameKind.Handover, true, true, 2, false, true));
        }

        [Test]
        public void EndingResolver_StandingWatchThresholdIsFiveMasts()
        {
            Assert.AreEqual(EndingId.ClearSky, EndingResolver.Resolve(
                CoreMode.Terms, FrameKind.Plain, true, false, 3, false, true));
            Assert.AreEqual(EndingId.StandingWatch, EndingResolver.Resolve(
                CoreMode.Terms, FrameKind.Plain, true, false, 3, true, true));
        }

        [Test]
        public void EndingResolver_FailedBurstIsRetryNotEnding()
        {
            Assert.AreEqual(EndingId.Retry, EndingResolver.Resolve(
                CoreMode.OpenMode, FrameKind.Handover, true, true, 2, true, false));
            Assert.AreEqual("RETRY", EndingResolver.Name(EndingId.Retry));
            Assert.AreEqual("C13", EndingResolver.Cinematic(EndingId.OpenChannel));
        }

        // ------------------------------------------------------- radio and text

        [Test]
        public void RadioBand_TunesAndLocksDeterministically()
        {
            Assert.AreEqual(1f, RadioBand.Signal(100f, 100f), 0.001f);
            Assert.AreEqual(0f, RadioBand.Signal(100.6f, 100f), 0.001f);
            Assert.IsTrue(RadioBand.IsLocked(100f, 100f));
            Assert.IsTrue(RadioBand.CanDecode(100.02f, 100f));
            Assert.IsFalse(RadioBand.CanDecode(100.3f, 100f));
            Assert.AreEqual("100.0 MHz", RadioBand.BandLabel(100f));
            Assert.AreEqual(RadioBand.MinimumFrequency, RadioBand.Clamp(10f));
            Assert.AreEqual(RadioBand.MaximumFrequency, RadioBand.Clamp(200f));
        }

        [Test]
        public void DialogueConditions_CompareNumericAndText()
        {
            Assert.IsTrue(DialogueConditions.Compare("5", "atLeast", "3"));
            Assert.IsFalse(DialogueConditions.Compare("2", "atLeast", "3"));
            Assert.IsTrue(DialogueConditions.Compare("yes", "truthy", ""));
            Assert.IsFalse(DialogueConditions.Compare("false", "truthy", ""));
            Assert.IsTrue(DialogueConditions.Compare("Full", "equals", "full"));
            Assert.IsTrue(DialogueConditions.Compare("abc", "contains", "b"));
        }

        [Test]
        public void RadioLibrary_IsCanonicalAndUnique()
        {
            Assert.GreaterOrEqual(RadioLibrary.Transmissions.Length, 12);
            var ids = new System.Collections.Generic.HashSet<string>();
            var carriers = new System.Collections.Generic.HashSet<float>();
            foreach (RadioTransmission transmission in RadioLibrary.Transmissions)
            {
                Assert.IsTrue(ids.Add(transmission.id), "duplicate id " + transmission.id);
                Assert.IsTrue(carriers.Add(transmission.carrier),
                    "duplicate carrier " + transmission.carrier);
                Assert.IsTrue(transmission.carrier >= RadioBand.MinimumFrequency &&
                              transmission.carrier <= RadioBand.MaximumFrequency);
                Assert.IsTrue(transmission.lines.Length > 0);
                Assert.IsFalse(string.IsNullOrEmpty(transmission.source));
                foreach (RadioLine line in transmission.lines)
                {
                    Assert.IsFalse(string.IsNullOrEmpty(line.speaker));
                    Assert.IsFalse(string.IsNullOrEmpty(line.text));
                }
            }
        }

        // ----------------------------------------------------------- manifest

        [Test]
        public void CampaignManifest_HasEveryCanonRecord()
        {
            string path = Path.Combine(Application.dataPath,
                "_Project/Resources/Data/campaign_manifest.json");
            Assert.IsTrue(File.Exists(path), path);
            CampaignManifest manifest = JsonUtility.FromJson<CampaignManifest>(
                File.ReadAllText(path));
            Assert.IsNotNull(manifest);
            Assert.AreEqual(31, manifest.missions.Length);
            Assert.AreEqual(10, manifest.regions.Length);
            Assert.AreEqual(18, manifest.cinematics.Length);
            Assert.AreEqual(4, manifest.endings.Length);

            int playable = 0;
            foreach (CampaignMission mission in manifest.missions)
                if (mission.playable) playable++;
            Assert.AreEqual(6, playable,
                "M1-M6 are flagged playable after the D19 Act I batch");

            for (int i = 3; i <= 6; i++)
            {
                bool found = false;
                foreach (CampaignMission mission in manifest.missions)
                {
                    if (mission.id != "M" + i) continue;
                    found = mission.playable;
                    break;
                }
                Assert.IsTrue(found, "M" + i + " must be playable in the manifest.");
            }

            Assert.AreEqual(214f, manifest.canon.islandKm2, 0.001f);
            Assert.AreEqual(70.3f, manifest.canon.playableKm2, 0.001f);
            Assert.AreEqual(143.7f, manifest.canon.scenicKm2, 0.001f);
            Assert.AreEqual(780, manifest.canon.mountVessaMetres);
            Assert.AreEqual(486, manifest.canon.campaignMinutes);
            Assert.AreEqual(12, manifest.canon.d12Minutes);

            float area = 0f;
            foreach (CampaignRegion region in manifest.regions)
                area += float.Parse(region.areaKm2);
            Assert.AreEqual(70.3f, area, 0.01f, "region areas sum to 70.3 km2");
        }

        [Test]
        public void CampaignManifest_EveryMissionHasObjectives()
        {
            string path = Path.Combine(Application.dataPath,
                "_Project/Resources/Data/campaign_manifest.json");
            CampaignManifest manifest = JsonUtility.FromJson<CampaignManifest>(
                File.ReadAllText(path));
            foreach (CampaignMission mission in manifest.missions)
            {
                Assert.IsNotNull(mission.objectives, mission.id);
                Assert.Greater(mission.objectives.Length, 0, mission.id);
                Assert.IsFalse(string.IsNullOrEmpty(mission.title), mission.id);
                Assert.IsFalse(string.IsNullOrEmpty(mission.summary), mission.id);
                Assert.IsFalse(string.IsNullOrEmpty(mission.location), mission.id);
            }
        }
    }
}
