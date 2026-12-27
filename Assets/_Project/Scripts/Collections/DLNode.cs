namespace Game.Collections
{
    public sealed class DLNode<T>
    {
        private T _value;

        internal DLNode(T value) => _value = value;

        public ref T Value => ref _value;
        public DLNode<T> Prev { get; internal set; }
        public DLNode<T> Next { get; internal set; }
    }
}
