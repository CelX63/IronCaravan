using Game.Collections;

namespace Game.Runtime
{
    public sealed class UIScreenStack
    {
        private const int InitialCapacity = 4;

        private readonly ArrayStack<UIScreen> _previous = new(InitialCapacity);

        public UIScreen Current { get; private set; }
        public bool HasPrevious => _previous.Count > 0;

        public void Push(UIScreen screen)
        {
            if (Current != null)
            {
                Current.Suspend();
                _previous.Push(Current);
            }
            Current = screen;
            Current.Open();
        }

        public void Back()
        {
            if (Current == null)
                return;
            Current.Close();
            _previous.TryPop(out UIScreen previous);
            Current = previous;
            if (Current != null)
                Current.Resume();
        }

        public void Clear()
        {
            while (Current != null)
                Back();
        }
    }
}
