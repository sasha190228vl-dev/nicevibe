namespace Game.Core
{
    public readonly struct DodgeConfiguration
    {
        public DodgeConfiguration(float distance, float duration, float cooldown)
        {
            Distance = distance;
            Duration = duration;
            Cooldown = cooldown;
        }

        public float Distance { get; }
        public float Duration { get; }
        public float Cooldown { get; }

        public static DodgeConfiguration Validate(DodgeConfiguration value)
        {
            return new DodgeConfiguration(
                value.Distance < 0f ? 0f : value.Distance,
                value.Duration < 0f ? 0f : value.Duration,
                value.Cooldown < 0f ? 0f : value.Cooldown >= 1f ? 0.999f : value.Cooldown);
        }
    }
}
