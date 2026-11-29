namespace Game.Core
{
    public sealed class ActionController
    {
        public IPlayerAction CurrentAction { get; private set; }

        public bool TryStart(IPlayerAction action)
        {
            if (action == null || ReferenceEquals(CurrentAction, action))
                return false;
            if (CurrentAction != null && !CurrentAction.CanBeInterrupted)
                return false;

            if (CurrentAction != null)
                CurrentAction.Interrupt();

            CurrentAction = action;
            CurrentAction.Begin();
            return true;
        }

        public bool Complete(IPlayerAction action)
        {
            if (action == null || !ReferenceEquals(CurrentAction, action))
                return false;

            CurrentAction.End();
            CurrentAction = null;
            return true;
        }
    }
}
