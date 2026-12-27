using System.Collections;
using Game.Runtime;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class StillPointerTests : MenuTestFixture
    {
        [UnityTest]
        public IEnumerator FirstClickInTheMenu_WorksWithoutMovingTheMouse()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Hover("QuitButton");
            yield return LoadScene(SceneNames.Boot);

            yield return Tap(Mouse.leftButton);
            yield return Settle();
            Assert.That(InScene<UIScreen>("QuitConfirmScreen").IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator FirstClickInTheStation_WorksWithoutMovingTheMouse()
        {
            yield return LoadStation();
            yield return Hover("MarketButton");
            yield return LoadStation();

            yield return Tap(Mouse.leftButton);
            yield return Settle();
            Assert.That(InScene<UIScreen>("MarketScreen").IsOpen, Is.True);
        }
    }
}
