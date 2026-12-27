using System;
using System.Collections.Generic;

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

        public void MergeSort(IComparer<T> comparer)
        {
            for (int runLength = 1; runLength < Count; runLength *= 2)
                MergeRuns(runLength, comparer);
        }

        private void MergeRuns(int runLength, IComparer<T> comparer)
        {
            DLNode<T> rest = Head;
            Head = null;
            Tail = null;
            while (rest != null)
            {
                DLNode<T> left = rest;
                DLNode<T> right = CutAfter(left, runLength);
                rest = CutAfter(right, runLength);
                AppendMerged(left, right, comparer);
            }
        }

        private void AppendMerged(DLNode<T> left, DLNode<T> right, IComparer<T> comparer)
        {
            while (left != null && right != null)
            {
                bool takesLeft = comparer.Compare(left.Value, right.Value) <= 0;
                if (takesLeft)
                    left = AppendAndAdvance(left);
                else
                    right = AppendAndAdvance(right);
            }
            while (left != null)
                left = AppendAndAdvance(left);
            while (right != null)
                right = AppendAndAdvance(right);
        }

        private DLNode<T> AppendAndAdvance(DLNode<T> node)
        {
            DLNode<T> next = node.Next;
            node.Prev = null;
            node.Next = null;
            if (Tail == null)
                Head = node;
            else
                Link(Tail, node);
            Tail = node;
            return next;
        }

        private static DLNode<T> CutAfter(DLNode<T> first, int length)
        {
            DLNode<T> last = first;
            for (int i = 1; i < length && last != null; i++)
                last = last.Next;
            if (last == null)
                return null;
            DLNode<T> rest = last.Next;
            last.Next = null;
            return rest;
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
