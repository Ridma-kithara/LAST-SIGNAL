using System;
using System.Collections;
using LastSignal.Data;
using LastSignal.Game;
using LastSignal.Menu;
using LastSignal.Player;
using LastSignal.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastSignal.UI
{
    /// <summary>
    /// D22 review-only playback. Launched with <c>-reviewEndings</c>, it loads
    /// the island and plays C11–C14 in real time, one after another, so a
    /// reviewer can record or watch the shipped ending presentation without a
    /// debug menu or a scripted seek. It never runs in normal gameplay and it
    /// never changes ending resolution or campaign state beyond the same
    /// unlock the ending service already records.
    /// </summary>
    public sealed class D22EndingReview : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-reviewEndings") < 0) return;
            var host = new GameObject("REVIEW_D22_ENDINGS");
            DontDestroyOnLoad(host);
            host.AddComponent<D22EndingReview>();
        }

        private IEnumerator Start()
        {
            Application.runInBackground = true;
            SettingsService.Load();
            SettingsService.SetSkipIntrosSession(true);
            GameSession.PendingOpeningCinematic = false;
            GameSession.ClearRestore();
            GameSession.ClearContinueTransition();
            SceneManager.LoadScene("Island_Phase6", LoadSceneMode.Single);

            for (float wait = 0f; wait < 25f; wait += Time.unscaledDeltaTime)
            {
                if (FindAnyObjectByType<D20WorldBootstrap>() != null &&
                    FindAnyObjectByType<ThirdPersonController>() != null)
                    break;
                yield return null;
            }
            yield return new WaitForSecondsRealtime(1.5f);

            // Give an external recorder a clean runway before the first fade.
            yield return new WaitForSecondsRealtime(8f);

            var service = D22EndingService.Instance;
            var order = new[]
            {
                EndingId.ClearSky, EndingId.BlackBox,
                EndingId.OpenChannel, EndingId.StandingWatch
            };
            foreach (EndingId ending in order)
            {
                if (service == null) service = D22EndingService.Instance;
                if (service == null) break;
                if (!service.Play(ending))
                {
                    Debug.LogWarning("[D22-REVIEW] Ending " + ending + " did not start.");
                    continue;
                }

                // The clip owns the screen for its canonical length; the end
                // screen then starts the automatic credit roll. Hold the end
                // screen long enough to show the credits beginning, then move
                // to the next canonical ending.
                float deadline = Time.realtimeSinceStartup + 260f;
                while (!service.EndScreenVisible &&
                       Time.realtimeSinceStartup < deadline)
                    yield return null;
                yield return new WaitForSecondsRealtime(4f);
                service.DismissForTest();
                yield return new WaitForSecondsRealtime(2f);
            }

            Debug.Log("[D22-REVIEW] Four ending presentations completed.");
            Application.Quit();
        }
    }
}
