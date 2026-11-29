using System;

namespace Game.Core
{
    public readonly struct DodgeStep
    {
        public DodgeStep(float distance, bool completed)
        {
            Distance = distance;
            Completed = completed;
        }

        public float Distance { get; }
        public bool Completed { get; }
    }

    public sealed class DodgeState : IPlayerAction, IInvulnerabilityProvider
    {
        private readonly float distance;
        private readonly float duration;
        private readonly float cooldown;
        private float timeRemaining;
        private float cooldownRemaining;
        private float directionX;
        private float directionZ = -1f;

        public DodgeState(float distance, float duration, float cooldown)
        {
            this.distance = Math.Max(0f, distance);
            this.duration = Math.Max(0f, duration);
            this.cooldown = Math.Min(0.999f, Math.Max(0f, cooldown));
        }

        public string Id => "dodge";
        public bool CanBeInterrupted => false;
        public bool IsDodging { get; private set; }
        public bool IsInvulnerable => IsDodging;
        public bool CanStart => !IsDodging && cooldownRemaining <= 0f && distance > 0f && duration > 0f;
        public float CooldownRemaining => cooldownRemaining;
        public float Distance => distance;
        public float DirectionX => directionX;
        public float DirectionZ => directionZ;

        public void SetDirection(float x, float z)
        {
            float length = (float)Math.Sqrt(x * x + z * z);
            if (length <= 0f)
            {
                directionX = 0f;
                directionZ = -1f;
                return;
            }

            directionX = x / length;
            directionZ = z / length;
        }

        public void Begin()
        {
            if (!CanStart)
                return;
            timeRemaining = duration;
            IsDodging = true;
        }

        public DodgeStep Advance(float deltaTime)
        {
            if (deltaTime <= 0f)
                return new DodgeStep(0f, false);

            if (!IsDodging)
            {
                cooldownRemaining = Math.Max(0f, cooldownRemaining - deltaTime);
                return new DodgeStep(0f, false);
            }

            float elapsed = Math.Min(timeRemaining, deltaTime);
            timeRemaining -= elapsed;
            bool completed = timeRemaining <= 0f;
            return new DodgeStep(distance * elapsed / duration, completed);
        }

        public void End()
        {
            Finish();
        }

        public void Interrupt()
        {
            Finish();
        }

        private void Finish()
        {
            if (!IsDodging)
                return;
            IsDodging = false;
            timeRemaining = 0f;
            cooldownRemaining = cooldown;
        }
    }
}
