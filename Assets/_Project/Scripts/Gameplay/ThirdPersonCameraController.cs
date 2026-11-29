using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using Game.Data;

namespace Game.Gameplay
{
    public sealed class ThirdPersonCameraController : MonoBehaviour
    {
        [SerializeField] private CameraSettings settings;
        [SerializeField] private Transform followTarget;

        private CinemachineCamera virtualCamera;
        private CinemachineOrbitalFollow orbitalFollow;
        private CinemachineDeoccluder deoccluder;
        private CinemachineCameraOffset cameraOffset;
        private CinemachineHardLookAt hardLookAt;
        private float desiredYaw;
        private float currentYaw;

        private void Awake()
        {
            if (followTarget == null)
                return;

            virtualCamera = GetComponent<CinemachineCamera>();
            if (virtualCamera == null)
                virtualCamera = gameObject.AddComponent<CinemachineCamera>();

            orbitalFollow = GetComponent<CinemachineOrbitalFollow>();
            if (orbitalFollow == null)
                orbitalFollow = gameObject.AddComponent<CinemachineOrbitalFollow>();

            deoccluder = GetComponent<CinemachineDeoccluder>();
            if (deoccluder == null)
                deoccluder = gameObject.AddComponent<CinemachineDeoccluder>();

            cameraOffset = GetComponent<CinemachineCameraOffset>();
            if (cameraOffset == null)
                cameraOffset = gameObject.AddComponent<CinemachineCameraOffset>();
            hardLookAt = GetComponent<CinemachineHardLookAt>();
            if (hardLookAt == null)
                hardLookAt = gameObject.AddComponent<CinemachineHardLookAt>();

            virtualCamera.Follow = followTarget;
            virtualCamera.LookAt = followTarget;
            desiredYaw = orbitalFollow.HorizontalAxis.Value;
            currentYaw = desiredYaw;
            ApplyConfiguration();
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (settings == null || orbitalFollow == null)
                return;

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                bool isLocked = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = isLocked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = isLocked;
            }

            if (Cursor.lockState == CursorLockMode.Locked && Mouse.current != null)
            {
                Vector2 delta = Mouse.current.delta.ReadValue();
                float horizontalDirection = settings.InvertHorizontal ? -1f : 1f;
                desiredYaw += delta.x * settings.HorizontalSensitivity * horizontalDirection * 0.1f;
                currentYaw = Mathf.Lerp(currentYaw, desiredYaw, 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.01f, settings.Smoothing)));
                orbitalFollow.HorizontalAxis.Value = currentYaw;
            }
        }

        private void ApplyConfiguration()
        {
            if (settings == null)
                return;

            var configuration = settings.Configuration;
            virtualCamera.Lens.FieldOfView = configuration.FieldOfView;
            orbitalFollow.Radius = configuration.Distance;
            orbitalFollow.VerticalAxis.Value = configuration.Inclination;
            orbitalFollow.TargetOffset = new Vector3(0f, 0.1f, 0f);
            cameraOffset.Offset = new Vector3(configuration.ShoulderOffset, 0f, 0f);
            cameraOffset.PreserveComposition = true;
            var obstacleAvoidance = deoccluder.AvoidObstacles;
            obstacleAvoidance.Enabled = true;
            deoccluder.AvoidObstacles = obstacleAvoidance;
            deoccluder.CollideAgainst = LayerMask.GetMask("Environment");
            deoccluder.MinimumDistanceFromTarget = configuration.MinimumDistance;
        }
    }
}
