using UnityEngine;
using DownhillDilemma.Core;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// Simple orbit/pan/zoom camera for viewing the mountain.
    /// </summary>
    public class MountainCameraController : MonoBehaviour
    {
        [Header("Orbit")]
        [SerializeField] private float orbitSpeed = 120f;
        [SerializeField] private float zoomSpeed = 10f;
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private float minDistance = 10f;
        [SerializeField] private float maxDistance = 100f;

        private Vector3 _pivot = Vector3.zero;
        private float _distance = 40f;
        private float _yaw;
        private float _pitch = 30f;

        private void LateUpdate()
        {
            // Right-click drag to orbit
            if (Input.GetMouseButton(1))
            {
                _yaw += Input.GetAxis("Mouse X") * orbitSpeed * Time.unscaledDeltaTime;
                _pitch -= Input.GetAxis("Mouse Y") * orbitSpeed * Time.unscaledDeltaTime;
                _pitch = Mathf.Clamp(_pitch, 5f, 85f);
            }

            // Middle-click drag to pan
            if (Input.GetMouseButton(2))
            {
                Vector3 right = transform.right * (-Input.GetAxis("Mouse X") * panSpeed * Time.unscaledDeltaTime);
                Vector3 up = transform.up * (-Input.GetAxis("Mouse Y") * panSpeed * Time.unscaledDeltaTime);
                _pivot += right + up;
            }

            // Scroll to zoom
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            _distance -= scroll * zoomSpeed;
            _distance = Mathf.Clamp(_distance, minDistance, maxDistance);

            // Apply
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0);
            transform.position = _pivot + rot * new Vector3(0, 0, -_distance);
            transform.LookAt(_pivot);
        }
    }
}

