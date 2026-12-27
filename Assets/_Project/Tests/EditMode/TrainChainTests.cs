using Game.Collections;
using Game.Simulation;
using NUnit.Framework;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace Game.Tests
{
    public sealed class TrainChainTests
    {
        private const float Spacing = 2f;

        [Test]
        public void Follow_SpacesEveryWagonBehindTheOneAhead()
        {
            TrainChain chain = CreateFollowingTrain();
            AssertDistances(chain, 10f, 8f, 6f);
        }

        [Test]
        public void InsertAfter_PushesTheRearBack()
        {
            TrainChain chain = CreateFollowingTrain();
            DLNode<WagonState> inserted = chain.InsertAfter(chain.Head, new WagonState { Load = 5f });
            chain.Follow(Spacing);
            AssertDistances(chain, 10f, 8f, 6f, 4f);
            Assert.That(chain.Head.Next, Is.SameAs(inserted));
            Assert.That(inserted.Value.Load, Is.EqualTo(5f));
        }

        [Test]
        public void SplitThenCouple_RejoinsTheCaravan()
        {
            TrainChain chain = CreateFollowingTrain();
            TrainChain detached = chain.Split(chain.Head);
            Assert.That(chain.Count, Is.EqualTo(1));
            Assert.That(detached.Count, Is.EqualTo(2));

            chain.Couple(detached);
            chain.Follow(Spacing);
            AssertDistances(chain, 10f, 8f, 6f);
            Assert.That(detached.Count, Is.EqualTo(0));
        }

        [Test]
        public void Reverse_PutsTheLastWagonFirst()
        {
            TrainChain chain = CreateFollowingTrain();
            chain.Reverse();
            AssertDistances(chain, 6f, 8f, 10f);
        }

        [Test]
        public void AutoArrange_PutsHeavyWagonsNextToTheLocomotive()
        {
            TrainChain chain = CreateLoadedTrain((1f, 0f), (12f, 0f), (20f, 0f), (12f, 15f));
            DLNode<WagonState> locomotive = chain.Head;
            chain.AutoArrange();
            Assert.That(chain.Head, Is.SameAs(locomotive));
            AssertWeights(chain, 1f, 27f, 20f, 12f);
        }

        [Test]
        public void AutoArrange_EqualWeights_KeepTheirOrder()
        {
            TrainChain chain = CreateLoadedTrain((1f, 0f), (10f, 2f), (12f, 0f), (11f, 1f));
            chain.AutoArrange();
            DLNode<WagonState> first = chain.Head.Next;
            Assert.That(first.Value.Mass, Is.EqualTo(10f));
            Assert.That(first.Next.Value.Mass, Is.EqualTo(12f));
            Assert.That(first.Next.Next.Value.Mass, Is.EqualTo(11f));
        }

        [Test]
        public void AutoArrange_ThenFollow_SpacesTheNewOrder()
        {
            TrainChain chain = CreateLoadedTrain((1f, 0f), (5f, 0f), (9f, 0f));
            chain.Head.Value.Distance = 10f;
            chain.AutoArrange();
            chain.Follow(Spacing);
            AssertDistances(chain, 10f, 8f, 6f);
            AssertWeights(chain, 1f, 9f, 5f);
        }

        [Test]
        public void AutoArrange_WithoutWagons_ChangesNothing()
        {
            var empty = new TrainChain();
            empty.AutoArrange();
            Assert.That(empty.Count, Is.EqualTo(0));

            TrainChain locomotiveOnly = CreateLoadedTrain((1f, 0f));
            locomotiveOnly.AutoArrange();
            AssertWeights(locomotiveOnly, 1f);
        }

        [Test]
        public void Follow_DoesNotAllocate()
        {
            TrainChain chain = CreateFollowingTrain();
            Assert.That(() => chain.Follow(Spacing), Is.Not.AllocatingGCMemory());
        }

        private static TrainChain CreateFollowingTrain()
        {
            var chain = new TrainChain();
            chain.Attach(new WagonState { Distance = 10f });
            chain.Attach(default);
            chain.Attach(default);
            chain.Follow(Spacing);
            return chain;
        }

        private static TrainChain CreateLoadedTrain(params (float Mass, float Load)[] wagons)
        {
            var chain = new TrainChain();
            foreach ((float mass, float load) in wagons)
                chain.Attach(new WagonState { Mass = mass, Load = load });
            return chain;
        }

        private static void AssertWeights(TrainChain chain, params float[] expected)
        {
            Assert.That(chain.Count, Is.EqualTo(expected.Length));
            DLNode<WagonState> node = chain.Head;
            foreach (float weight in expected)
            {
                Assert.That(node.Value.Weight, Is.EqualTo(weight));
                node = node.Next;
            }
        }

        private static void AssertDistances(TrainChain chain, params float[] expected)
        {
            Assert.That(chain.Count, Is.EqualTo(expected.Length));
            DLNode<WagonState> node = chain.Head;
            foreach (float distance in expected)
            {
                Assert.That(node.Value.Distance, Is.EqualTo(distance));
                node = node.Next;
            }
        }
    }
}
