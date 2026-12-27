using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public sealed class WorkshopScreenTests : MenuTestFixture
    {
        [UnityTest]
        public IEnumerator BuyingAWagon_AddsItToTheListAndTheStation()
        {
            yield return OpenWorkshop(CreateExpeditionWith(360, WagonKind.Armored));
            Assert.That(FocusedButton, Is.EqualTo("BuyCargoWagon"));
            yield return Tap(Keyboard.enterKey);
            Assert.That(ShopGold(), Is.EqualTo("210"));
            Assert.That(RowText("CargoWagon", "Owned"), Is.EqualTo("1"));
            Assert.That(LabelIn(ShopRow("Wagon2"), "Name"), Is.EqualTo("CARGO"));
            Assert.That(InScene<Transform>("Wagon_Cargo(Clone)"), Is.Not.Null);

            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(FocusedButton, Is.EqualTo("WorkshopButton"));
            Assert.That(Label("GOLDValue"), Is.EqualTo("210"));
            Assert.That(Label("CARGOValue"), Is.EqualTo("0 OF 20 T"));
        }

        [UnityTest]
        public IEnumerator TooExpensiveParts_ShowNoGoldAndAreSkipped()
        {
            yield return OpenWorkshop(CreateExpeditionWith(20, WagonKind.Armored));
            Assert.That(FocusedButton, Is.EqualTo("WorkshopBackButton"));
            Assert.That(RowText("Boiler", "BlockedMark"), Is.EqualTo("NO GOLD"));
            Assert.That(InScene<MenuButton>("CanyonButton").interactable, Is.False);

            yield return Tap(Keyboard.leftArrowKey);
            Assert.That(FocusedButton, Is.EqualTo("BuyTrack"));
            yield return Tap(Keyboard.enterKey);
            Assert.That(ShopGold(), Is.EqualTo("5"));
            Assert.That(RowText("Track", "Owned"), Is.EqualTo("1"));
            Assert.That(FocusedButton, Is.EqualTo("WorkshopBackButton"));
        }

        [UnityTest]
        public IEnumerator Boiler_IsSoldOnce()
        {
            yield return OpenWorkshop(CreateExpeditionWith(600, WagonKind.Armored));
            yield return Click("BuyBoiler");
            Assert.That(RowText("Boiler", "BlockedMark"), Is.EqualTo("FULL"));
            Assert.That(ShopGold(), Is.EqualTo("350"));
        }

        [UnityTest]
        public IEnumerator WithoutWagonsAndGold_TheFirstWagonIsFree()
        {
            yield return LoadStation(CreateExpeditionWith(0));
            Assert.That(Label("ReadyText"), Is.EqualTo("NO WAGONS LEFT"));
            Assert.That(InScene<MenuButton>("BoardButton").interactable, Is.False);
            yield return Click("WorkshopButton");
            yield return Settle();
            Assert.That(RowText("ArmoredWagon", "Price"), Is.EqualTo("FREE"));

            yield return Click("BuyArmoredWagon");
            Assert.That(RowText("ArmoredWagon", "Price"), Is.EqualTo("200"));
            yield return Tap(Keyboard.escapeKey);
            yield return Settle();
            Assert.That(Label("PASSENGERSValue"), Is.EqualTo("0 OF 8"));
            Assert.That(InScene<MenuButton>("BoardButton").interactable, Is.True);
        }

        private IEnumerator OpenWorkshop(Expedition expedition)
        {
            yield return LoadStation(expedition);
            yield return Click("WorkshopButton");
            yield return Settle();
        }

        private static string ShopGold() => LabelIn(InScene<WorkshopView>(), "GOLDValue");

        private static string RowText(string part, string label) =>
            LabelIn(InScene<WorkshopRowView>(part + "Row"), label);

        private static WagonRowView ShopRow(string row)
        {
            foreach (WagonRowView view in InScene<WorkshopView>().GetComponentsInChildren<WagonRowView>())
                if (view.name == row)
                    return view;
            return null;
        }
    }
}
