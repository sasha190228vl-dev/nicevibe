namespace Game.Core
{
    public sealed class InterruptibleTestAction : IPlayerAction
    {
        public string Id => "test_action";
        public bool CanBeInterrupted => true;
        public bool IsActive { get; private set; }

        public void Begin()
        {
            IsActive = true;
        }

        public void End()
        {
            IsActive = false;
        }

        public void Interrupt()
        {
            IsActive = false;
        }
    }
}
