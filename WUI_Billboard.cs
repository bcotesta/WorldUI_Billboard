// Brandon Cotesta - 11/17/2025

using UnityEngine;

namespace bcotestacore.UI
{
    public class WUI_Billboard : MonoBehaviour
    {
        [Header("Billboard Settings")]
        [Tooltip("The camera to face. If null, will use Camera.main")]
        [SerializeField] private Camera targetCamera;

        [Header("Billboard Mode")]
        [Tooltip("LookAt: Fully faces camera. LookAtInverted: Faces away from camera. CameraForward: Matches camera forward direction")]
        [SerializeField] private BillboardMode mode = BillboardMode.LookAt;

        [Header("Rotation Options")]
        [Tooltip("Lock rotation on specific axes")]
        [SerializeField] private bool lockX = false;
        [SerializeField] private bool lockY = false;
        [SerializeField] private bool lockZ = false;

        [Header("Smoothing")]
        [Tooltip("Enable smooth rotation transition")]
        [SerializeField] private bool useSmoothing = false;
        [Tooltip("Rotation smoothing speed")]
        [SerializeField] private float smoothSpeed = 5f;

        [Header("Distance Scaling")]
        [Tooltip("Enable scaling based on distance from camera")]
        [SerializeField] private bool useDistanceScaling = true;
        [Tooltip("Reference distance where scale = baseScale")]
        [SerializeField] private float referenceDistance = 10f;
        [Tooltip("Base scale at reference distance")]
        [SerializeField] private float baseScale = 1f;
        [Tooltip("Minimum scale limit")]
        [SerializeField] private float minScale = 0.5f;
        [Tooltip("Maximum scale limit")]
        [SerializeField] private float maxScale = 2f;
        [Tooltip("Enable smooth scale transition")]
        [SerializeField] private bool useScaleSmoothing = true;
        [Tooltip("Scale smoothing speed")]
        [SerializeField] private float scaleSmootingSpeed = 5f;

        private Vector3 _initialRotation;
        private Vector3 _initialScale;

        public enum BillboardMode
        {
            LookAt,         // UI faces the camera
            LookAtInverted, // UI faces away from camera
            CameraForward   // UI rotation matches camera forward direction
        }

        private void Start()
        {
            // Cache initial rotation and scale
            _initialRotation = transform.eulerAngles;
            _initialScale = transform.localScale;

            // Get camera reference if not assigned
            if (targetCamera == null)
            {
                targetCamera = Camera.main;

                if (targetCamera == null)
                {
                    Debug.LogWarning("WUI_Billboard: No camera found! Make sure your camera has the 'MainCamera' tag.");
                }
            }
        }

        private void LateUpdate()
        {
            if (targetCamera == null)
                return;

            UpdateBillboard();

            if (useDistanceScaling)
            {
                UpdateDistanceScaling();
            }
        }

        private void UpdateBillboard()
        {
            Quaternion targetRotation;

            switch (mode)
            {
                case BillboardMode.LookAt:
                    // Make UI face the camera
                    Vector3 directionToCamera = targetCamera.transform.position - transform.position;
                    targetRotation = Quaternion.LookRotation(directionToCamera);
                    break;

                case BillboardMode.LookAtInverted:
                    // Make UI face away from camera (useful for certain effects)
                    Vector3 directionFromCamera = transform.position - targetCamera.transform.position;
                    targetRotation = Quaternion.LookRotation(directionFromCamera);
                    break;

                case BillboardMode.CameraForward:
                    // Make UI match camera's forward direction (common for world space UI)
                    targetRotation = Quaternion.LookRotation(targetCamera.transform.forward);
                    break;

                default:
                    targetRotation = transform.rotation;
                    break;
            }

            // Apply axis locks if needed
            if (lockX || lockY || lockZ)
            {
                Vector3 eulerRotation = targetRotation.eulerAngles;

                if (lockX) eulerRotation.x = _initialRotation.x;
                if (lockY) eulerRotation.y = _initialRotation.y;
                if (lockZ) eulerRotation.z = _initialRotation.z;

                targetRotation = Quaternion.Euler(eulerRotation);
            }

            // Apply rotation (with or without smoothing)
            if (useSmoothing)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothSpeed);
            }
            else
            {
                transform.rotation = targetRotation;
            }
        }

        private void UpdateDistanceScaling()
        {
            // Calculate distance from camera
            float distance = Vector3.Distance(transform.position, targetCamera.transform.position);

            // Calculate scale factor based on distance
            // Scale proportionally with distance to maintain apparent size
            float scaleFactor = (distance / referenceDistance) * baseScale;

            // Clamp scale to min/max limits
            scaleFactor = Mathf.Clamp(scaleFactor, minScale, maxScale);

            // Apply scale uniformly to all axes
            Vector3 targetScale = _initialScale * scaleFactor;

            // Apply scale (with or without smoothing)
            if (useScaleSmoothing)
            {
                transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSmootingSpeed);
            }
            else
            {
                transform.localScale = targetScale;
            }
        }

        // Public method to manually set the target camera
        public void SetTargetCamera(Camera camera)
        {
            targetCamera = camera;
        }

        // Public method to change billboard mode at runtime
        public void SetBillboardMode(BillboardMode newMode)
        {
            mode = newMode;
        }

        // Public method to enable/disable distance scaling at runtime
        public void SetDistanceScaling(bool enabled)
        {
            useDistanceScaling = enabled;

            // Reset to initial scale if disabled
            if (!enabled)
            {
                transform.localScale = _initialScale;
            }
        }

        // Public method to set reference distance
        public void SetReferenceDistance(float distance)
        {
            referenceDistance = Mathf.Max(0.1f, distance);
        }
    }
}
