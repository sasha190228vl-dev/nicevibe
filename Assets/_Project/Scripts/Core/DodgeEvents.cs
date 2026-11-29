namespace Game.Core
{
    public readonly struct DodgeStartedEvent
    {
        public DodgeStartedEvent(float distance)
        {
            Distance = distance;
        }

        public float Distance { get; }
    }

    public readonly struct DodgeEndedEvent
    {
        public DodgeEndedEvent(float distance)
        {
            Distance = distance;
        }

        public float Distance { get; }
    }
}
