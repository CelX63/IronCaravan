using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class MarketTests : MenuTestFixture
    {
        private const string Market = "MarketScreen";
        private const string Leaderboard = "LeaderboardScreen";

        [UnityTest]
        public IEnumerator MarketButton_OpensTheCityMarketAndEscReturns()
        {
            yield return OpenMarket(CreateExpedition(WagonKind.Armored, WagonKind.Cargo));
            Assert.That(InScene<UIScreen>(Market).IsOpen, Is.True);
            Assert.That(InScene<GamePause>().IsPaused, Is.True);
            Assert.That(LabelIn(InScene<UIScreen>(Market), "Title"), Is.EqualTo("SALT JUNCTION MARKET"));
            Assert.That(FocusedButton, Is.EqualTo("Row1"));

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(InScene<UIScreen>(Market).IsVisible, Is.False);
            Assert.That(InScene<GamePause>().IsPaused, Is.False);
            Assert.That(FocusedButton, Is.EqualTo("MarketButton"));
        }

        [UnityTest]
        public IEnumerator Headers_SortAndASecondClickTurnsTheOrder()
        {
            yield return OpenMarket(CreateExpedition(WagonKind.Cargo));
            AssertFirstRows("CLOCK", "SILK", "TEA");

            yield return Click("WeightHeader");
            AssertFirstRows("WOOL", "COAL", "CLOCK");
            yield return Click("WeightHeader");
            AssertFirstRows("SPICE", "SILK");
            yield return Click("RarityHeader");
            AssertFirstRows("CLOCK", "SPICE", "SILK");
        }

        [UnityTest]
        public IEnumerator Rows_BuyAndSellWithTheKeyboard()
        {
            yield return OpenMarket(CreateExpedition(WagonKind.Cargo));
            yield return Tap(Keyboard.downArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("Row2"));
            Assert.That(RowText(2, "ActionLabel"), Is.EqualTo("BUY"));

            yield return Tap(Keyboard.enterKey);
            Assert.That(MarketGold(), Is.EqualTo("10"));
            Assert.That(Label("LoadAmount"), Is.EqualTo("3 OF 20 T"));
            Assert.That(RowText(2, "ActionLabel"), Is.EqualTo("SELL"));
            yield return Tap(Keyboard.upArrowKey);
            Assert.That(RowText(1, "WagonMark"), Is.EqualTo("NO GOLD"));
            Assert.That(RowText(2, "WagonMark"), Is.EqualTo("LOADED"));

            yield return Click("Row2");
            Assert.That(MarketGold(), Is.EqualTo("100"));
            Assert.That(Label("LoadAmount"), Is.EqualTo("0 OF 20 T"));
        }

        [UnityTest]
        public IEnumerator Prices_AreMarkedLowAndHigh()
        {
            yield return OpenMarket(CreateExpedition(WagonKind.Cargo));
            Assert.That(RowText(3, "Price"), Is.EqualTo("84"));
            Assert.That(RowText(3, "PriceLevel"), Is.EqualTo("HIGH"));
            Assert.That(RowText(10, "Name"), Is.EqualTo("SALT"));
            Assert.That(RowText(10, "PriceLevel"), Is.EqualTo("LOW"));
            Assert.That(RowText(1, "PriceLevel"), Is.Null);
        }

        [UnityTest]
        public IEnumerator AutoLoadThenSellAll_FillsAndEmptiesTheWagon()
        {
            yield return OpenMarket(CreateExpeditionWith(400, WagonKind.Armored, WagonKind.Cargo));
            Assert.That(InScene<MenuButton>("SellAllButton").interactable, Is.False);
            yield return Click("AutoLoadButton");
            Assert.That(Label("LoadAmount"), Is.EqualTo("20 OF 20 T"));
            Assert.That(InScene<MenuButton>("AutoLoadButton").interactable, Is.False);
            Assert.That(FocusedButton, Is.EqualTo("BackButton"));

            yield return Click("SellAllButton");
            Assert.That(MarketGold(), Is.EqualTo("400"));
            Assert.That(FocusedButton, Is.EqualTo("AutoLoadButton"));
            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(Label("CARGOValue"), Is.EqualTo("0 OF 20 T"));
        }

        [UnityTest]
        public IEnumerator AutoArrange_MovesTheRealWagonsHeaviestFirst()
        {
            yield return OpenMarket(CreateExpeditionWith(400, WagonKind.Armored, WagonKind.Cargo));
            Assert.That(WagonPlace("Wagon_Armored"), Is.GreaterThan(WagonPlace("Wagon_Cargo")));
            yield return Click("AutoLoadButton");
            yield return Click("AutoArrangeButton");
            Assert.That(Expedition.Train.WagonAt(0).Kind, Is.EqualTo(WagonKind.Cargo));
            Assert.That(WagonPlace("Wagon_Cargo"), Is.GreaterThan(WagonPlace("Wagon_Armored")));
            Assert.That(LabelIn(InScene<WagonRowView>("Wagon1"), "Weight"), Is.EqualTo("32 T"));
        }

        [UnityTest]
        public IEnumerator EmptyTrain_DisablesTheWagonButtons()
        {
            Expedition train = CreateExpedition();
            yield return OpenMarket(train);
            foreach (string button in new[] { "SellAllButton", "AutoLoadButton", "AutoArrangeButton" })
                Assert.That(InScene<MenuButton>(button).interactable, Is.False);
            Assert.That(Label("LoadAmount"), Is.EqualTo("NO CARGO WAGON"));
            Assert.That(RowText(1, "WagonMark"), Is.EqualTo("NO ROOM"));

            yield return Tap(Keyboard.enterKey);
            Assert.That(train.Gold, Is.EqualTo(DefaultGold));
            yield return Tap(Keyboard.rightArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("LeaderboardButton"));
        }

        [UnityTest]
        public IEnumerator Leaderboard_OpensAtThePlayerAndScrollsToBothEnds()
        {
            yield return OpenMarket(CreateExpedition(WagonKind.Cargo));
            yield return Click("LeaderboardButton");
            yield return Settle();
            Assert.That(InScene<UIScreen>(Market).IsVisible, Is.False);
            Assert.That(FocusedButton, Is.EqualTo("LeaderboardBackButton"));
            Assert.That(PlayerRows(), Is.EqualTo(1));

            RowScrollbar scrollbar = InScene<LeaderboardView>().GetComponentInChildren<RowScrollbar>();
            yield return DragTo(scrollbar, 1f);
            Assert.That(TopRank(), Is.EqualTo("1"));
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

        private IEnumerator OpenMarket(Expedition expedition)
        {
            yield return LoadStation(expedition);
            yield return Click("MarketButton");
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

        private static float WagonPlace(string prefab)
        {
            Transform train = InScene<ParkedTrainView>().transform;
            return train.InverseTransformPoint(InScene<Transform>(prefab + "(Clone)").position).z;
        }

        private static string MarketGold() => LabelIn(InScene<UIScreen>(Market), "GOLDValue");

        private static string RowText(int row, string label) => LabelIn(InScene<CargoRowView>("Row" + row), label);

        private static string TopRank() => LabelIn(InScene<TraderRowView>("Row1"), "Rank");

        private static int PlayerRows()
        {
            int count = 0;
            foreach (TraderRowView row in InScene<LeaderboardView>().GetComponentsInChildren<TraderRowView>())
                if (LabelIn(row, "PlayerMark") != null)
                    count++;
            return count;
        }

        private static void AssertFirstRows(params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
                Assert.That(RowText(i + 1, "Name"), Is.EqualTo(names[i]));
        }
    }
}
