using System.Collections.Generic;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class TrainChain
    {
        private static readonly IComparer<WagonState> HeaviestFirst = new WeightComparer();

        private readonly DoublyLinkedList<WagonState> _wagons;

        public TrainChain() : this(new DoublyLinkedList<WagonState>()) { }

        private TrainChain(DoublyLinkedList<WagonState> wagons) => _wagons = wagons;

        public DLNode<WagonState> Head => _wagons.Head;
        public DLNode<WagonState> Tail => _wagons.Tail;
        public int Count => _wagons.Count;

        public DLNode<WagonState> Attach(WagonState wagon) => _wagons.AddLast(wagon);

        public DLNode<WagonState> InsertAfter(DLNode<WagonState> ahead, WagonState wagon) =>
            _wagons.InsertAfter(ahead, wagon);

        public TrainChain Split(DLNode<WagonState> last) => new(_wagons.SplitAfter(last));

        public void Couple(TrainChain detached) => _wagons.Concat(detached._wagons);

        public void MoveCoupling(TrainChain detached, int attachedCount)
        {
            Couple(detached);
            DLNode<WagonState> last = Head;
            for (int i = 1; i < attachedCount; i++)
                last = last.Next;
            detached.Couple(Split(last));
        }

        public void Reverse() => _wagons.Reverse();

        public void AutoArrange()
        {
            DoublyLinkedList<WagonState> wagonsBehindLocomotive = _wagons.SplitAfter(_wagons.Head);
            wagonsBehindLocomotive.MergeSort(HeaviestFirst);
            _wagons.Concat(wagonsBehindLocomotive);
        }

        public void Follow(float spacing)
        {
            for (DLNode<WagonState> node = _wagons.Head.Next; node != null; node = node.Next)
                node.Value.Distance = node.Prev.Value.Distance - spacing;
        }

        private sealed class WeightComparer : IComparer<WagonState>
        {
            public int Compare(WagonState a, WagonState b) => b.Weight.CompareTo(a.Weight);
        }
    }
}
