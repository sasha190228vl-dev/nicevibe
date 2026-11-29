using UnityEngine;
using Game.Core;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "AgentStats", menuName = "Game/Agent Stats")]
    public sealed class AgentStats : ScriptableObject
    {
        [SerializeField, Min(0f)] private float speedPercent = 100f;
        [SerializeField] private MovementSettings movementSettings;

        public float SpeedPercent => speedPercent;
        public MovementSettings MovementSettings => movementSettings;

        public float CalculateFinalSpeed()
        {
            if (movementSettings == null)
                return 0f;
            return MovementCalculator.CalculateAgentSpeed(movementSettings.BaseSpeed, speedPercent);
        }

        private void OnValidate()
        {
            speedPercent = Mathf.Max(0f, speedPercent);
        }
    }
}
