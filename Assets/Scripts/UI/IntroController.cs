using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Controls the Intro scene: fade in splash, wait, then transition to MainMenu.
    /// Shows an interstitial ad before transitioning (skipped if ad-free).
    /// </summary>
    public class IntroController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup splashGroup;
        [SerializeField] private float fadeInDuration = 1f;
        [SerializeField] private float holdDuration = 2f;
        [SerializeField] private float fadeOutDuration = 0.5f;

        private void Start()
        {
            // If no CanvasGroup assigned, try to find one on this GameObject's canvas
            if (splashGroup == null)
                splashGroup = GetComponentInChildren<CanvasGroup>();

            StartCoroutine(IntroSequence());
        }

        private IEnumerator IntroSequence()
        {
            if (splashGroup != null)
            {
                splashGroup.alpha = 0f;

                // Fade in
                float t = 0f;
                while (t < fadeInDuration)
                {
                    t += Time.deltaTime;
                    splashGroup.alpha = Mathf.Clamp01(t / fadeInDuration);
                    yield return null;
                }

                splashGroup.alpha = 1f;
                yield return new WaitForSeconds(holdDuration);

                // Fade out
                t = 0f;
                while (t < fadeOutDuration)
                {
                    t += Time.deltaTime;
                    splashGroup.alpha = 1f - Mathf.Clamp01(t / fadeOutDuration);
                    yield return null;
                }
            }
            else
            {
                yield return new WaitForSeconds(2f);
            }

            // Show ad then go to main menu
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitial(() =>
                {
                    SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.MainMenu);
                });
            }
            else
            {
                SceneFlowManager.Instance.LoadScene(SceneFlowManager.Scenes.MainMenu);
            }
        }
    }
}

