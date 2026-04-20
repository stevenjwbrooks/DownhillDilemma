using UnityEngine;
using UnityEngine.InputSystem;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Orbit/pan/zoom camera controller using the new Input System.
    /// Reads from the "Camera" action map in InputSystem_Actions.inputactions.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        private const float OrbitSpeed = 0.3f;
        private const float PanSpeed = 0.05f;
        private const float ZoomSpeed = 0.1f;
        private const float MinZoomDistance = 5f;
        private const float MaxZoomDistance = 80f;

        [SerializeField] private Transform pivot;

        private float orbitYaw;
        private float orbitPitch = 30f;
        private float zoomDistance = 30f;
        private Vector3 pivotTarget;

        private InputAction orbitAction;
        private InputAction panAction;
        private InputAction zoomAction;

        private void Awake()
        {
            if (pivot == null)
            {
                var pivotGo = new GameObject("CameraPivot");
                pivot = pivotGo.transform;
            }

            pivotTarget = pivot.position;
        }

        private void OnEnable()
        {
            // Locate the InputActionAsset in memory (auto-loaded by the Input System).
            var allAssets = Resources.FindObjectsOfTypeAll<InputActionAsset>();
            InputActionAsset asset = allAssets.Length > 0 ? allAssets[0] : null;

            if (asset != null)
            {
                var cameraMap = asset.FindActionMap("Camera", throwIfNotFound: false);
                if (cameraMap != null)
                {
                    orbitAction = cameraMap.FindAction("Orbit");
                    panAction = cameraMap.FindAction("Pan");
                    zoomAction = cameraMap.FindAction("Zoom");
                    orbitAction?.Enable();
                    panAction?.Enable();
                    zoomAction?.Enable();
                    cameraMap.Enable();
                }
                else
                {
                    Debug.LogWarning("[CameraController] 'Camera' action map not found. Add 'Orbit', 'Pan', 'Zoom' to a 'Camera' map in InputSystem_Actions.inputactions.");
                }
            }
        }

        private void OnDisable()
        {
            orbitAction?.Disable();
            panAction?.Disable();
            zoomAction?.Disable();
        }

        private void Update()
        {
            HandleOrbit();
            HandlePan();
            HandleZoom();
            ApplyCameraTransform();
        }

        /// <summary>Smoothly moves the camera pivot to focus on a world position.</summary>
        public void FocusOn(Vector3 worldPosition)
        {
            pivotTarget = worldPosition;
        }

        private void HandleOrbit()
        {
            Vector2 delta = Vector2.zero;
            if (orbitAction != null)
                delta = orbitAction.ReadValue<Vector2>();
            else if (Mouse.current != null && Mouse.current.rightButton.isPressed)
                delta = Mouse.current.delta.ReadValue();

            if (delta.sqrMagnitude < 0.01f) return;
            orbitYaw += delta.x * OrbitSpeed;
            orbitPitch -= delta.y * OrbitSpeed;
            orbitPitch = Mathf.Clamp(orbitPitch, 5f, 85f);
        }

        private void HandlePan()
        {
            Vector2 delta = Vector2.zero;
            if (panAction != null)
                delta = panAction.ReadValue<Vector2>();
            else if (Mouse.current != null && Mouse.current.middleButton.isPressed)
                delta = Mouse.current.delta.ReadValue();

            if (delta.sqrMagnitude < 0.01f) return;
            Vector3 right = transform.right;
            Vector3 up = Vector3.up;
            pivotTarget -= (right * delta.x + up * delta.y) * PanSpeed * zoomDistance;
        }

        private void HandleZoom()
        {
            float scroll = 0f;
            if (zoomAction != null)
                scroll = zoomAction.ReadValue<float>();
            else if (Mouse.current != null)
                scroll = Mouse.current.scroll.ReadValue().y;

            zoomDistance -= scroll * ZoomSpeed;
            zoomDistance = Mathf.Clamp(zoomDistance, MinZoomDistance, MaxZoomDistance);
        }

        private void ApplyCameraTransform()
        {
            pivot.position = Vector3.Lerp(pivot.position, pivotTarget, Time.deltaTime * 8f);

            Quaternion rotation = Quaternion.Euler(orbitPitch, orbitYaw, 0f);
            Vector3 offset = rotation * new Vector3(0f, 0f, -zoomDistance);
            transform.position = pivot.position + offset;
            transform.LookAt(pivot.position);
        }
    }
}
