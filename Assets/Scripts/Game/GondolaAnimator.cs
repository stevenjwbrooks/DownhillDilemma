using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Continuously lerps a gondola mesh between two world positions over a fixed travel duration.
    /// </summary>
    public class GondolaAnimator : MonoBehaviour
    {
        private const float DefaultTravelDuration = 5f;

        [SerializeField] private float travelDuration = DefaultTravelDuration;

        private Vector3 bottomPosition;
        private Vector3 topPosition;
        private float elapsed;
        private bool goingUp = true;

        private void Update()
        {
            if (bottomPosition == topPosition) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / travelDuration);

            transform.position = goingUp
                ? Vector3.Lerp(bottomPosition, topPosition, t)
                : Vector3.Lerp(topPosition, bottomPosition, t);

            if (elapsed >= travelDuration)
            {
                elapsed = 0f;
                goingUp = !goingUp;
            }
        }

        /// <summary>Sets the bottom and top world positions the gondola travels between.</summary>
        public void SetEndpoints(Vector3 bottom, Vector3 top)
        {
            bottomPosition = bottom;
            topPosition = top;
            transform.position = bottom;
            elapsed = 0f;
            goingUp = true;
        }
    }
}
