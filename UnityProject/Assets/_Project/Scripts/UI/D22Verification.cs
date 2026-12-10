#if UNITY_EDITOR || DEBUG
using System;
using System.Collections;
using System.IO;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.Survival;
using LastSignal.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastSignal.Diagnostics
{
    /// <summary>
    /// D22 built-player verification. Launch the real app with <c>-verifyD22</c>.
    /// It proves the URP renderer feature, every player-facing graphics override,
    /// the four canonical ending clips and their end screens, and the canonical
    /// ending-condition precedence. It never reports a pass from an editor-only
    /// state and never invents a visual-quality result.
    /// </summary>
    public sealed class D22Verification : MonoBehaviour
    {
        private const string DefaultEvidenceDir =
            "/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Documentation/04_Audit/Evidence/D22";
        private const string IslandScene = "Island_Phase6";

        private string evidenceDir = DefaultEvidenceDir;
        private int failures;
        private bool slotBackedUp;
        private string slotBackupMain;
        private string slotBackupBak;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-verifyD22") < 0) return;
            var host = new GameObject("VERIFY_D22");
            DontDestroyOnLoad(host);
            host.AddComponent<D22Verification>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            ApplyEvidenceDirOverride();
            ApplyRequestedResolution();
            Directory.CreateDirectory(evidenceDir);
            Debug.Log("[D22-VERIFY] start");

            SettingsService.Load();
            SettingsService.SetSkipIntrosSession(true);
            GameSession.PendingOpeningCinematic = false;
            GameSession.ClearRestore();
            // SaveSlotCount is 3; a verification run must use a real slot and
            // must put the owner's record back exactly as it found it.
            GameSession.CurrentSlot = 3;
            BackupVerificationSlot();
            SceneManager.LoadScene(IslandScene, LoadSceneMode.Single);

            for (float wait = 0f; wait < 20f; wait += Time.unscaledDeltaTime)
            {
                if (FindAnyObjectByType<LastSignal.World.D20WorldBootstrap>() != null &&
                    FindAnyObjectByType<LastSignal.World.D21VisualQuality>() != null)
                    break;
                yield return null;
            }
            yield return null;
            yield return null;

            // ------------------------------------------------------ render path
            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Check(urp != null, "built player renders through a UniversalRenderPipelineAsset");

            bool hasSsao = false;
            int featureCount = 0;
            if (urp != null && urp.rendererDataList.Length > 0 &&
                urp.rendererDataList[0] is UniversalRendererData rendererData)
            {
                var features = rendererData.rendererFeatures;
                featureCount = features != null ? features.Count : 0;
                for (int i = 0; i < featureCount; i++)
                {
                    if (features[i] is ScreenSpaceAmbientOcclusion) hasSsao = true;
                }
            }
            Check(hasSsao, "URP renderer carries the D22 screen-space ambient occlusion feature");
            Debug.Log("[D22-VERIFY] rendererFeatures=" + featureCount);

            var quality = FindAnyObjectByType<LastSignal.World.D21VisualQuality>();
            Check(quality != null, "D22 visual quality host exists in the built world");
            if (quality != null)
            {
                quality.BuildForTest();
                Check(quality.HasCoreEffects(), "core post-processing profile is installed");
                Check(quality.HasOptionalEffects(),
                    "motion blur and depth of field components are installed");
            }

            // ---------------------------------------------- graphics overrides
            if (urp != null)
            {
                LastSignal.World.D22GraphicsSettings.SetRenderScale(0.8f);
                yield return null;
                Check(Mathf.Abs(urp.renderScale - 0.8f) < 0.01f,
                    "render scale override reaches the URP asset");
                LastSignal.World.D22GraphicsSettings.SetRenderScale(1f);
            }

            LastSignal.World.D22GraphicsSettings.SetTextureQuality(2);
            yield return null;
            Check(QualitySettings.globalTextureMipmapLimit == 2,
                "texture quality override reaches the mip limit");
            LastSignal.World.D22GraphicsSettings.SetTextureQuality(0);

            LastSignal.World.D22GraphicsSettings.SetShadowQuality(1);
            yield return null;
            Check(QualitySettings.shadows == UnityEngine.ShadowQuality.HardOnly,
                "shadow quality override reaches QualitySettings");
            LastSignal.World.D22GraphicsSettings.SetShadowQuality(2);

            var camera = Camera.main;
            var cameraData = camera != null ? camera.GetUniversalAdditionalCameraData() : null;
            Check(cameraData != null, "gameplay camera carries URP additional data");
            if (cameraData != null)
            {
                LastSignal.World.D22GraphicsSettings.SetAntiAliasing(0);
                yield return null;
                Check(cameraData.antialiasing == AntialiasingMode.None,
                    "anti-aliasing override reaches the camera");
                LastSignal.World.D22GraphicsSettings.SetAntiAliasing(2);
                yield return null;
                Check(cameraData.antialiasing ==
                      AntialiasingMode.SubpixelMorphologicalAntiAliasing,
                    "SMAA override reaches the camera");

                LastSignal.World.D22GraphicsSettings.SetPostProcessing(false);
                yield return null;
                Check(!cameraData.renderPostProcessing,
                    "post-processing toggle reaches the camera");
                LastSignal.World.D22GraphicsSettings.SetPostProcessing(true);
                yield return null;
                Check(cameraData.renderPostProcessing,
                    "post-processing restored on the camera");
            }

            LastSignal.World.D22GraphicsSettings.SetVSync(false);
            yield return null;
            Check(QualitySettings.vSyncCount == 0, "V-Sync override reaches QualitySettings");
            LastSignal.World.D22GraphicsSettings.SetVSync(true);

            if (quality != null)
            {
                LastSignal.World.D22GraphicsSettings.SetMotionBlur(true);
                LastSignal.World.D22GraphicsSettings.SetDepthOfField(true);
                yield return null;
                quality.Profile.TryGet<MotionBlur>(out var blur);
                quality.Profile.TryGet<DepthOfField>(out var dof);
                Check(blur != null && blur.active, "motion blur option activates the volume effect");
                Check(dof != null && dof.active, "depth of field option activates the volume effect");
                LastSignal.World.D22GraphicsSettings.SetMotionBlur(false);
                LastSignal.World.D22GraphicsSettings.SetDepthOfField(false);
                yield return null;
                Check(blur != null && !blur.active, "motion blur option deactivates cleanly");
                Check(dof != null && !dof.active, "depth of field option deactivates cleanly");
            }

            yield return Capture("D22_GRAPHICS_ISLAND");

            LastSignal.World.D22GraphicsSettings.SetAmbientOcclusion(false);
            yield return null;
            Check(!LastSignal.World.D22GraphicsSettings.AmbientOcclusionActive,
                "SSAO can be disabled for Low and Medium presets");
            yield return Capture("D22_SSAO_OFF");
            LastSignal.World.D22GraphicsSettings.SetAmbientOcclusion(true);
            yield return null;
            Check(LastSignal.World.D22GraphicsSettings.AmbientOcclusionActive,
                "SSAO can be enabled for High and Ultra presets");
            yield return Capture("D22_SSAO_ON");
            LastSignal.World.D22GraphicsSettings.SetAmbientOcclusion(false);

            // ------------------------------------------------ ending conditions
            int disclosureMasts = FrameMath.MinimumDisabledMastsForDisclosure;
            Check(EndingResolver.Resolve(CoreMode.OpenMode, FrameKind.Handover, true, true,
                      disclosureMasts, true, true) == EndingId.OpenChannel,
                "canonical precedence resolves Open Channel");
            Check(EndingResolver.Resolve(CoreMode.Terms, FrameKind.Plain, true, false,
                      0, false, true) == EndingId.StandingWatch,
                "canonical precedence resolves Standing Watch");
            Check(EndingResolver.Resolve(CoreMode.Terms, FrameKind.Disclosure, false, false,
                      0, false, true) == EndingId.BlackBox,
                "canonical precedence resolves Black Box");
            Check(EndingResolver.Resolve(CoreMode.Terms, FrameKind.Plain, false, false,
                      0, false, true) == EndingId.ClearSky,
                "canonical precedence resolves Clear Sky");
            Check(EndingResolver.Resolve(CoreMode.Terms, FrameKind.Plain, false, false,
                      0, false, false) == EndingId.Retry,
                "an incomplete burst never resolves an ending");

            var endings = new[]
            {
                EndingId.ClearSky, EndingId.BlackBox,
                EndingId.OpenChannel, EndingId.StandingWatch
            };
            foreach (var ending in endings)
            {
                yield return VerifyEnding(ending);
            }

            // Leave the player in a clean default state.
            LastSignal.World.D22GraphicsSettings.ResetToDefaults();
            SettingsService.SetSkipIntrosSession(false);
            RestoreVerificationSlot();

            Debug.Log("[D22-VERIFY] COMPLETE failures=" + failures +
                      " exit=" + (failures == 0 ? 0 : 1));
            Application.Quit(failures == 0 ? 0 : 1);
        }

        private IEnumerator VerifyEnding(EndingId ending)
        {
            var clip = D22EndingLibrary.For(ending);
            Check(clip != null, "ending clip exists for " + EndingResolver.Name(ending));
            if (clip == null) yield break;

            Check(clip.ShotCount == 5, clip.id + " carries the five-beat ending structure");
            float expectedDuration =
                (ending == EndingId.OpenChannel || ending == EndingId.StandingWatch)
                    ? 140f : 120f;
            Check(Mathf.Abs(clip.duration - expectedDuration) < 0.01f,
                clip.id + " runs the canonical " + expectedDuration + "-second length");
            Check(Mathf.Abs(clip.shots[4].start + clip.shots[4].length - clip.duration) < 0.01f,
                clip.id + " ends exactly on the title card");
            Check(clip.shots[4].title == EndingResolver.Name(ending),
                clip.id + " final frame is the canonical title card");

            var service = D22EndingService.Instance;
            Check(service != null, "ending service is present in the built player");
            if (service == null) yield break;

            Check(service.Play(ending), "ending " + clip.id + " starts");
            for (int i = 0; i < 600 && (service.Player == null || !service.Player.IsPlaying); i++)
                yield return null;
            var player = service.Player;
            Check(player != null && player.IsPlaying, "ending " + clip.id + " is playing");

            var motor = FindAnyObjectByType<ThirdPersonController>();
            Check(motor != null && !motor.ControlEnabled,
                "player input is locked during " + clip.id);

            if (player != null)
            {
                yield return null;
                player.SeekForTest(10f);
                yield return null;
                yield return null;
                yield return Capture("D22_ENDING_" + clip.id + "_ROOM");
                player.SeekForTest(60f);
                yield return null;
                yield return null;
                yield return Capture("D22_ENDING_" + clip.id + "_ISLAND");
                player.SeekForTest(90f);
                yield return null;
                yield return null;
                yield return Capture("D22_ENDING_" + clip.id + "_OUTCOME");
                player.CompleteForTest();
            }

            for (int i = 0; i < 600 && !service.EndScreenVisible; i++) yield return null;
            Check(service.EndScreenVisible, "ending " + clip.id + " reaches its end screen");
            Check(service.CreditsRolling, "ending " + clip.id + " starts the closing credits");
            yield return null;
            yield return Capture("D22_ENDING_" + clip.id + "_SCREEN");

            var campaign = FindAnyObjectByType<CampaignStateService>();
            Check(campaign != null && campaign.IsEndingUnlocked(
                      D22EndingService.EndingKey(ending)),
                "ending " + clip.id + " is recorded in campaign state");

            service.DismissForTest();
            yield return null;
            Check(!service.EndScreenVisible, "end screen dismisses cleanly");
        }

        private void Check(bool condition, string label)
        {
            if (condition)
            {
                Debug.Log("[D22-VERIFY] PASS " + label);
                return;
            }
            failures++;
            Debug.LogError("[D22-VERIFY] FAIL " + label);
        }

        private void ApplyRequestedResolution()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
            {
                if (args[i] != "-d22Res") continue;
                string[] parts = args[i + 1].Split('x', 'X');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int width) &&
                    int.TryParse(parts[1], out int height) &&
                    width >= 320 && height >= 240)
                {
                    Screen.SetResolution(width, height, false);
                }
                return;
            }
        }

        private void ApplyEvidenceDirOverride()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
            {
                if (args[i] != "-evidenceDir") continue;
                evidenceDir = args[i + 1];
                return;
            }
        }

        private void BackupVerificationSlot()
        {
            try
            {
                string path = SaveGameService.SlotPath(3);
                string root = Path.GetDirectoryName(path) ?? Application.persistentDataPath;
                slotBackupMain = Path.Combine(root, "d22_verify_slot3_main.bak");
                slotBackupBak = Path.Combine(root, "d22_verify_slot3_bak.bak");
                if (File.Exists(slotBackupMain)) File.Delete(slotBackupMain);
                if (File.Exists(slotBackupBak)) File.Delete(slotBackupBak);
                if (File.Exists(path)) File.Copy(path, slotBackupMain, true);
                if (File.Exists(path + ".bak")) File.Copy(path + ".bak", slotBackupBak, true);
                slotBackedUp = true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[D22-VERIFY] slot backup failed: " + exception.Message);
            }
        }

        private void RestoreVerificationSlot()
        {
            if (!slotBackedUp) return;
            slotBackedUp = false;
            try
            {
                string path = SaveGameService.SlotPath(3);
                if (File.Exists(slotBackupMain))
                {
                    File.Copy(slotBackupMain, path, true);
                    File.Delete(slotBackupMain);
                }
                else if (File.Exists(path))
                {
                    File.Delete(path);
                }

                if (File.Exists(slotBackupBak))
                {
                    File.Copy(slotBackupBak, path + ".bak", true);
                    File.Delete(slotBackupBak);
                }
                else if (File.Exists(path + ".bak"))
                {
                    File.Delete(path + ".bak");
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[D22-VERIFY] slot restore failed: " + exception.Message);
            }
        }

        private void OnApplicationQuit()
        {
            RestoreVerificationSlot();
        }

        private IEnumerator Capture(string label)
        {
            string path = Path.Combine(evidenceDir, label + ".png");
            if (File.Exists(path)) File.Delete(path);
            ScreenCapture.CaptureScreenshot(path);
            for (int i = 0; i < 60 && !File.Exists(path); i++) yield return null;
            Check(File.Exists(path), "screenshot " + label);
        }
    }
}
#endif
