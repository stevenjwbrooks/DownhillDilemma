using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.UI
{
    /// <summary>
    /// Runs the intro flow: shows an interstitial ad (unless ad-removal purchased), then navigates to MainMenu.
    /// </summary>
    public class IntroController : MonoBehaviour
    {
        private void Start()
        {
            bool adRemoved = SaveManager.Instance != null && SaveManager.Instance.IsAdRemovalPurchased();

            if (adRemoved || AdManager.Instance == null)
            {
                SceneFlowManager.Instance.LoadMainMenu();
                return;
            }

            AdManager.Instance.ShowInterstitial(() =>
            {
                SceneFlowManager.Instance.LoadMainMenu();
            });
        }
    }
}
