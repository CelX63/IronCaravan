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
