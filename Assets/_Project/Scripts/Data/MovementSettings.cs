using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "MovementSettings", menuName = "Game/Movement Settings")]
    public sealed class MovementSettings : ScriptableObject
    {
        [SerializeField, Min(0f)] private float baseSpeed = 12f;
        [SerializeField, Min(0f)] private float acceleration = 80f;
        [SerializeField, Min(0f)] private float braking = 100f;
        [SerializeField, Min(0f)] private float rotationSpeed = 720f;

        public float BaseSpeed => baseSpeed;
        public float Acceleration => acceleration;
        public float Braking => braking;
        public float RotationSpeed => rotationSpeed;

        private void OnValidate()
        {
            baseSpeed = Mathf.Max(0f, baseSpeed);
            acceleration = Mathf.Max(0f, acceleration);
            braking = Mathf.Max(0f, braking);
            rotationSpeed = Mathf.Max(0f, rotationSpeed);
        }
    }
}
