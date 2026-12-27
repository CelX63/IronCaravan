using System;
using Game.Collections;
using NUnit.Framework;

namespace Game.Tests
{
    public sealed class DoublyLinkedListTests
    {
        [Test]
        public void AddLast_KeepsOrder() => AssertItems(Create(1, 2, 3), 1, 2, 3);

        [Test]
        public void InsertAfter_Middle_LinksBothNeighbours()
        {
            DoublyLinkedList<int> list = Create(1, 3);
            list.InsertAfter(list.Head, 2);
            AssertItems(list, 1, 2, 3);
        }

        [Test]
        public void InsertAfter_Tail_MovesTail()
        {
            DoublyLinkedList<int> list = Create(1);
            DLNode<int> inserted = list.InsertAfter(list.Tail, 2);
            Assert.That(list.Tail, Is.SameAs(inserted));
            AssertItems(list, 1, 2);
        }

        [TestCase(0, new[] { 2, 3 })]
        [TestCase(1, new[] { 1, 3 })]
        [TestCase(2, new[] { 1, 2 })]
        public void Remove_AnyPosition_RelinksNeighbours(int index, int[] expected)
        {
            DoublyLinkedList<int> list = Create(1, 2, 3);
            DLNode<int> node = NodeAt(list, index);
            list.Remove(node);
            AssertItems(list, expected);
            Assert.That(node.Prev, Is.Null);
            Assert.That(node.Next, Is.Null);
        }

        [Test]
        public void Remove_OnlyNode_EmptiesListAndAllowsReuse()
        {
            DoublyLinkedList<int> list = Create(1);
            list.Remove(list.Head);
            AssertItems(list);
            list.AddLast(2);
            AssertItems(list, 2);
        }

        [TestCase(0, new[] { 1 }, new[] { 2, 3, 4 })]
        [TestCase(1, new[] { 1, 2 }, new[] { 3, 4 })]
        [TestCase(3, new[] { 1, 2, 3, 4 }, new int[0])]
        public void SplitAfter_SeparatesBothParts(int index, int[] kept, int[] detached)
        {
            DoublyLinkedList<int> list = Create(1, 2, 3, 4);
            DoublyLinkedList<int> rest = list.SplitAfter(NodeAt(list, index));
            AssertItems(list, kept);
            AssertItems(rest, detached);
        }

        [TestCase(new[] { 1, 2 }, new[] { 3, 4 })]
        [TestCase(new int[0], new[] { 1, 2 })]
        [TestCase(new[] { 1, 2 }, new int[0])]
        public void Concat_MovesNodesAndEmptiesOther(int[] first, int[] second)
        {
            DoublyLinkedList<int> list = Create(first);
            DoublyLinkedList<int> other = Create(second);
            var expected = new int[first.Length + second.Length];
            first.CopyTo(expected, 0);
            second.CopyTo(expected, first.Length);

            list.Concat(other);

            AssertItems(list, expected);
            AssertItems(other);
        }

        [Test]
        public void Concat_WithItself_Throws()
        {
            DoublyLinkedList<int> list = Create(1, 2);
            Assert.Throws<ArgumentException>(() => list.Concat(list));
            AssertItems(list, 1, 2);
        }

        [TestCase(new int[0], new int[0])]
        [TestCase(new[] { 1 }, new[] { 1 })]
        [TestCase(new[] { 1, 2, 3 }, new[] { 3, 2, 1 })]
        public void Reverse_SwapsOrder(int[] items, int[] expected)
        {
            DoublyLinkedList<int> list = Create(items);
            list.Reverse();
            AssertItems(list, expected);
        }

        [Test]
        public void SplitThenConcat_RestoresTheChain()
        {
            DoublyLinkedList<int> list = Create(1, 2, 3, 4);
            list.Concat(list.SplitAfter(list.Head.Next));
            AssertItems(list, 1, 2, 3, 4);
        }

        private static DoublyLinkedList<int> Create(params int[] items)
        {
            var list = new DoublyLinkedList<int>();
            foreach (int item in items)
                list.AddLast(item);
            return list;
        }

        private static DLNode<int> NodeAt(DoublyLinkedList<int> list, int index)
        {
            DLNode<int> node = list.Head;
            for (int i = 0; i < index; i++)
                node = node.Next;
            return node;
        }

        private static void AssertItems(DoublyLinkedList<int> list, params int[] expected)
        {
            Assert.That(list.Count, Is.EqualTo(expected.Length));
            DLNode<int> node = list.Head;
            foreach (int item in expected)
            {
                Assert.That(node.Value, Is.EqualTo(item));
                node = node.Next;
            }
            Assert.That(node, Is.Null);
            node = list.Tail;
            for (int i = expected.Length - 1; i >= 0; i--)
            {
                Assert.That(node.Value, Is.EqualTo(expected[i]));
                node = node.Prev;
            }
            Assert.That(node, Is.Null);
        }
    }
}
