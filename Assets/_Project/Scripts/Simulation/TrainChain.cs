using Game.Collections;

namespace Game.Simulation
{
    public sealed class TrainChain
    {
        private readonly DoublyLinkedList<WagonState> _wagons;

        public TrainChain() : this(new DoublyLinkedList<WagonState>()) { }

        private TrainChain(DoublyLinkedList<WagonState> wagons) => _wagons = wagons;

        public DLNode<WagonState> Head => _wagons.Head;
        public int Count => _wagons.Count;

        public DLNode<WagonState> Attach(WagonState wagon) => _wagons.AddLast(wagon);

        public DLNode<WagonState> InsertAfter(DLNode<WagonState> ahead, WagonState wagon) =>
            _wagons.InsertAfter(ahead, wagon);

        public TrainChain Split(DLNode<WagonState> last) => new(_wagons.SplitAfter(last));

        public void Couple(TrainChain detached) => _wagons.Concat(detached._wagons);

        public void Reverse() => _wagons.Reverse();

        public void Follow(float spacing)
        {
            for (DLNode<WagonState> node = _wagons.Head.Next; node != null; node = node.Next)
                node.Value.Distance = node.Prev.Value.Distance - spacing;
        }
    }
}
