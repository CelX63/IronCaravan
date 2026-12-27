using System.Collections;
using Game.Runtime;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class MarketTests : MenuTestFixture
    {
        private const string Market = "MarketScreen";
        private const string Leaderboard = "LeaderboardScreen";

        [UnityTest]
        public IEnumerator MarketKey_OpensTheScreenAndEscReturnsToTheJourney()
        {
            yield return OpenMarket(cargoWagons: 1, armoredWagons: 0);
            Assert.That(InScene<UIScreen>(Market).IsOpen, Is.True);
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
            Assert.That(FocusedButton, Is.EqualTo("AutoLoadButton"));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<UIScreen>(Market).IsVisible, Is.False);
            Assert.That(InScene<GamePause>().IsPaused, Is.False);
            Assert.That(Locomotive.enabled, Is.True);
        }

        [UnityTest]
        public IEnumerator MarketKey_IsIgnoredInTheEditorAndWhilePaused()
        {
            yield return LoadWorld();
            yield return Tap(Keyboard.tKey);
            yield return Tap(Keyboard.mKey);
            Assert.That(InScene<UIScreen>(Market).IsOpen, Is.False);

            yield return Tap(Keyboard.tKey);
            yield return Tap(Keyboard.escapeKey);
            yield return Tap(Keyboard.mKey);
            Assert.That(InScene<UIScreen>(Market).IsOpen, Is.False);
            Assert.That(InScene<UIScreen>("PauseScreen").IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator Headers_SortAndASecondClickTurnsTheOrder()
        {
            yield return OpenMarket(cargoWagons: 1, armoredWagons: 0);
            AssertFirstRows("CLOCK", "SILK", "TEA");

            yield return Click("WeightHeader");
            AssertFirstRows("WOOL", "COAL", "CLOCK");
            yield return Click("WeightHeader");
            AssertFirstRows("SPICE", "SILK", "TEA");
            yield return Click("RarityHeader");
            AssertFirstRows("CLOCK", "SPICE", "SILK");
        }

        [UnityTest]
        public IEnumerator AutoLoad_FillsTheWagonOnceAndMarksTheGoods()
        {
            yield return OpenMarket(cargoWagons: 1, armoredWagons: 0);
            for (int press = 0; press < 2; press++)
            {
                yield return Tap(Keyboard.enterKey);
                Assert.That(Label("LoadAmount"), Is.EqualTo("17 OF 20 T"));
                Assert.That(Train.FirstWagon.Value.Load, Is.EqualTo(17f));
            }
            Assert.That(LoadedRows(), Is.EqualTo(4));

            yield return Click("PriceHeader");
            Assert.That(LoadedRows(), Is.EqualTo(4));
        }

        [UnityTest]
        public IEnumerator AutoArrange_MovesTheRealWagonsHeaviestFirst()
        {
            yield return OpenMarket(cargoWagons: 1, armoredWagons: 1);
            Assert.That(FirstWagonName(), Is.EqualTo("Wagon_Armored"));
            yield return Tap(Keyboard.enterKey);
            yield return Tap(Keyboard.downArrowKey);
            yield return Tap(Keyboard.enterKey);
            Assert.That(FirstWagonName(), Is.EqualTo("Wagon_Cargo"));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            yield return Tap(Keyboard.mKey);
            Assert.That(Label("LoadAmount"), Is.EqualTo("17 OF 20 T"));
        }

        [UnityTest]
        public IEnumerator EmptyTrain_DisablesTheWagonButtons()
        {
            yield return OpenMarket(cargoWagons: 0, armoredWagons: 0);
            Assert.That(InScene<MenuButton>("AutoLoadButton").interactable, Is.False);
            Assert.That(InScene<MenuButton>("AutoArrangeButton").interactable, Is.False);
            Assert.That(Label("LoadAmount"), Is.EqualTo("NO CARGO WAGON"));
            Assert.That(FocusedButton, Is.EqualTo("PriceHeader"));

            yield return Click("AutoLoadButton");
            Assert.That(FocusedButton, Is.EqualTo("PriceHeader"));
            yield return Tap(Keyboard.rightArrowKey);
            yield return Tap(Keyboard.rightArrowKey);
            yield return Tap(Keyboard.rightArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("LeaderboardButton"));
            yield return Tap(Keyboard.upArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("LeaderboardButton"));
        }

        [UnityTest]
        public IEnumerator Leaderboard_ScrollsToBothEndsAndReturnsToTheMarket()
        {
            yield return OpenMarket(cargoWagons: 1, armoredWagons: 0);
            yield return Click("LeaderboardButton");
            yield return Settle();
            Assert.That(InScene<UIScreen>(Market).IsVisible, Is.False);
            Assert.That(FocusedButton, Is.EqualTo("LeaderboardBackButton"));
            Assert.That(TopRank(), Is.EqualTo("1"));
            Assert.That(PlayerRows(), Is.EqualTo(1));

            RowScrollbar scrollbar = InScene<LeaderboardView>().GetComponentInChildren<RowScrollbar>();
            yield return Tap(Keyboard.downArrowKey);
            Assert.That(TopRank(), Is.EqualTo("2"));
            Set(Mouse.scroll, new Vector2(0f, -120f));
            yield return null;
            Set(Mouse.scroll, Vector2.zero);
            yield return null;
            Assert.That(TopRank(), Is.EqualTo("3"));

            yield return DragTo(scrollbar, 0f);
            Assert.That(TopRank(), Is.EqualTo("9993"));
            yield return DragTo(scrollbar, 1f);
            Assert.That(TopRank(), Is.EqualTo("1"));
            Assert.That(FocusedButton, Is.EqualTo("LeaderboardBackButton"));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<UIScreen>(Market).IsVisible, Is.True);
            Assert.That(FocusedButton, Is.EqualTo("LeaderboardButton"));
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
        }

        private TrainFollowView Train => Locomotive.GetComponent<TrainFollowView>();

        private IEnumerator OpenMarket(int cargoWagons, int armoredWagons)
        {
            yield return LoadWorld();
            for (int i = 0; i < cargoWagons; i++)
                yield return Tap(Keyboard.digit1Key);
            for (int i = 0; i < armoredWagons; i++)
                yield return Tap(Keyboard.digit2Key);
            yield return Tap(Keyboard.mKey);
            yield return Settle();
        }

        private IEnumerator DragTo(RowScrollbar scrollbar, float height)
        {
            var track = (RectTransform)scrollbar.transform;
            Rect area = track.rect;
            Set(Mouse.position, (Vector2)track.TransformPoint(area.center));
            yield return null;
            Press(Mouse.leftButton);
            yield return null;
            Vector2 target = new(area.center.x, Mathf.Lerp(area.yMin, area.yMax, height));
            Set(Mouse.position, (Vector2)track.TransformPoint(target));
            yield return null;
            Release(Mouse.leftButton);
            yield return null;
        }

        private string FirstWagonName()
        {
            return IsNextToLocomotive("Wagon_Cargo") ? "Wagon_Cargo" : "Wagon_Armored";
        }

        private bool IsNextToLocomotive(string prefab)
        {
            Transform wagon = InScene<Transform>(prefab + "(Clone)");
            return Vector3.Distance(Locomotive.transform.position, wagon.position) < 3f;
        }

        private static string Label(string objectName) => InScene<TMP_Text>(objectName).text;

        private static TMP_Text LabelIn(Component row, string objectName)
        {
            foreach (TMP_Text label in row.GetComponentsInChildren<TMP_Text>(true))
                if (label.name == objectName)
                    return label;
            return null;
        }

        private static string TopRank() => LabelIn(InScene<TraderRowView>("Row1"), "Rank").text;

        private static int PlayerRows()
        {
            int count = 0;
            foreach (TraderRowView row in InScene<LeaderboardView>().GetComponentsInChildren<TraderRowView>())
                if (LabelIn(row, "PlayerMark").enabled)
                    count++;
            return count;
        }

        private static int LoadedRows()
        {
            int count = 0;
            foreach (CargoRowView row in InScene<MarketTableView>().GetComponentsInChildren<CargoRowView>())
                if (LabelIn(row, "LoadedMark").enabled)
                    count++;
            return count;
        }

        private static void AssertFirstRows(params string[] names)
        {
            CargoRowView[] rows = InScene<MarketTableView>().GetComponentsInChildren<CargoRowView>();
            for (int i = 0; i < names.Length; i++)
                Assert.That(LabelIn(rows[i], "Name").text, Is.EqualTo(names[i]));
        }
    }
}
