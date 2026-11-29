using UnityEngine;
using Game.Core;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "CameraSettings", menuName = "Game/Camera Settings")]
    public sealed class CameraSettings : ScriptableObject
    {
        [SerializeField, Min(3f)] private float distance = 8f;
        [SerializeField, Range(20f, 90f)] private float fieldOfView = 50f;
        [SerializeField, Range(20f, 80f)] private float inclination = 40f;
        [SerializeField, Min(0.01f)] private float horizontalSensitivity = 2f;
        [SerializeField, Range(0f, 1f)] private float smoothing = 0.08f;
        [SerializeField, Min(0.5f)] private float minimumDistance = 1f;
        [SerializeField, Range(0f, 2f)] private float shoulderOffset = 0.7f;
        [SerializeField] private bool invertHorizontal;
        [SerializeField] private bool invertVertical;

        public float Distance => distance;
        public float FieldOfView => fieldOfView;
        public float Inclination => inclination;
        public float HorizontalSensitivity => horizontalSensitivity;
        public float Smoothing => smoothing;
        public float MinimumDistance => minimumDistance;
        public float ShoulderOffset => shoulderOffset;
        public bool InvertHorizontal => invertHorizontal;
        public bool InvertVertical => invertVertical;

        public CameraConfiguration Configuration => CameraConfiguration.Validate(
            new CameraConfiguration(distance, fieldOfView, inclination, horizontalSensitivity, smoothing, minimumDistance, shoulderOffset));

        private void OnValidate()
        {
            CameraConfiguration validated = Configuration;
            distance = validated.Distance;
            fieldOfView = validated.FieldOfView;
            inclination = validated.Inclination;
            horizontalSensitivity = validated.HorizontalSensitivity;
            smoothing = validated.Smoothing;
            minimumDistance = validated.MinimumDistance;
            shoulderOffset = validated.ShoulderOffset;
        }
    }
}
