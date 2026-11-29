using UnityEngine;
using Game.Core;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "DodgeSettings", menuName = "Game/Dodge Settings")]
    public sealed class DodgeSettings : ScriptableObject
    {
        [SerializeField, Min(0f)] private float distance = 5f;
        [SerializeField, Min(0f)] private float duration = 0.25f;
        [SerializeField, Range(0f, 0.999f)] private float cooldown = 0.6f;

        public float Distance => distance;
        public float Duration => duration;
        public float Cooldown => cooldown;
        public DodgeConfiguration Configuration => DodgeConfiguration.Validate(new DodgeConfiguration(distance, duration, cooldown));

        private void OnValidate()
        {
            DodgeConfiguration validated = Configuration;
            distance = validated.Distance;
            duration = validated.Duration;
            cooldown = validated.Cooldown;
        }
    }
}
