namespace Game.Core
{
    public interface IPlayerAction
    {
        string Id { get; }
        bool CanBeInterrupted { get; }
        void Begin();
        void End();
        void Interrupt();
    }
}
