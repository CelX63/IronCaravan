using System;

namespace Game.Collections
{
    public sealed class DoublyLinkedList<T>
    {
        public DLNode<T> Head { get; private set; }
        public DLNode<T> Tail { get; private set; }
        public int Count { get; private set; }

        public DLNode<T> AddLast(T value)
        {
            var node = new DLNode<T>(value);
            if (Tail == null)
                Head = node;
            else
                Link(Tail, node);
            Tail = node;
            Count++;
            return node;
        }

        public DLNode<T> InsertAfter(DLNode<T> node, T value)
        {
            if (node == Tail)
                return AddLast(value);
            var inserted = new DLNode<T>(value);
            Link(inserted, node.Next);
            Link(node, inserted);
            Count++;
            return inserted;
        }

        public void Remove(DLNode<T> node)
        {
            if (node == Head)
                Head = node.Next;
            else
                node.Prev.Next = node.Next;
            if (node == Tail)
                Tail = node.Prev;
            else
                node.Next.Prev = node.Prev;
            node.Prev = null;
            node.Next = null;
            Count--;
        }

        public DoublyLinkedList<T> SplitAfter(DLNode<T> node)
        {
            var detached = new DoublyLinkedList<T>();
            if (node == Tail)
                return detached;
            detached.Head = node.Next;
            detached.Tail = Tail;
            detached.Count = CountFrom(node.Next);
            detached.Head.Prev = null;
            node.Next = null;
            Tail = node;
            Count -= detached.Count;
            return detached;
        }

        public void Concat(DoublyLinkedList<T> other)
        {
            if (other == this)
                throw new ArgumentException("A list cannot be joined to itself.", nameof(other));
            if (other.Count == 0)
                return;
            if (Count == 0)
                Head = other.Head;
            else
                Link(Tail, other.Head);
            Tail = other.Tail;
            Count += other.Count;
            other.Head = null;
            other.Tail = null;
            other.Count = 0;
        }

        public void Reverse()
        {
            for (DLNode<T> node = Head; node != null; node = node.Prev)
                (node.Prev, node.Next) = (node.Next, node.Prev);
            (Head, Tail) = (Tail, Head);
        }

        private static void Link(DLNode<T> first, DLNode<T> second)
        {
            first.Next = second;
            second.Prev = first;
        }

        private static int CountFrom(DLNode<T> first)
        {
            int count = 0;
            for (DLNode<T> node = first; node != null; node = node.Next)
                count++;
            return count;
        }
    }
}
