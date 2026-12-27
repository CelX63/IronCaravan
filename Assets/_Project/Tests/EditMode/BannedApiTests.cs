using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public sealed class BannedApiTests
    {
        private static readonly Regex BannedCall = new(
            @"\b(Stack|Queue|LinkedList|PriorityQueue)\s*<|\.\s*Sort\s*\(|\.\s*OrderBy(Descending)?\s*\(");

        [Test]
        public void GameplayCode_DoesNotUseBannedApis()
        {
            string scripts = Path.Combine(Application.dataPath, "_Project", "Scripts");
            string[] files = Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories);
            Assert.That(files, Is.Not.Empty);

            foreach (string file in files)
                Assert.That(BannedCall.IsMatch(File.ReadAllText(file)), Is.False, file);
        }

        [TestCase("new Stack<int>()")]
        [TestCase("Queue<Passenger> line;")]
        [TestCase("new LinkedList<int>()")]
        [TestCase("new PriorityQueue<int, int>()")]
        [TestCase("goods.Sort();")]
        [TestCase("Array.Sort(goods);")]
        [TestCase("goods.OrderBy(Price)")]
        public void Pattern_CatchesBannedApi(string code) =>
            Assert.That(BannedCall.IsMatch(code), Is.True);

        [TestCase("new ArrayStack<int>(4)")]
        [TestCase("new RingQueue<int>(4)")]
        [TestCase("new DoublyLinkedList<int>()")]
        public void Pattern_AllowsOwnCollections(string code) =>
            Assert.That(BannedCall.IsMatch(code), Is.False);
    }
}
