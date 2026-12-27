using System.Collections;
using Game.Runtime;
using Game.Simulation;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Tests
{
    public sealed class CanyonLoopTests : MenuTestFixture
    {
        private static readonly GridCell FirstCell = new(0, 1);

        [UnityTest]
        public IEnumerator Workshop_LeadsToTheCanyonAndBackWithTheLaidTrack()
        {
            yield return LoadScene(SceneNames.Boot);
            yield return Tap(Keyboard.enterKey);
            yield return WaitForScene(SceneNames.Station);
            yield return Click("WorkshopButton");
            yield return Settle();
            yield return Click("BuyTrack");
            yield return VisitCanyon();
            TrackEditorView editor = InScene<TrackEditorView>();
            Assert.That(editor.TrackLeft, Is.EqualTo(1));
            yield return ClickCell(editor, FirstCell);
            Assert.That(editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.EastWest));

            yield return Tap(Keyboard.escapeKey);
            yield return WaitForScene(SceneNames.Station);
            Assert.That(InScene<UIScreen>("WorkshopScreen").IsOpen, Is.True);
            Assert.That(LabelIn(InScene<WorkshopRowView>("TrackRow"), "Owned"), Is.EqualTo("1"));
            Assert.That(InScene<UIScreen>("ArrivalScreen").IsOpen, Is.False);

            yield return VisitCanyon();
            editor = InScene<TrackEditorView>();
            Assert.That(editor.TrackLeft, Is.EqualTo(0));
            Assert.That(editor.TrackAt(FirstCell), Is.EqualTo(TrackSides.EastWest));
        }

        [UnityTest]
        public IEnumerator BuiltCanyon_OpensOldBridgeOnTheMap()
        {
            Expedition expedition = CreateExpedition(WagonKind.Armored);
            yield return LoadStation(expedition);
            yield return Click("WorkshopButton");
            yield return Settle();
            Assert.That(Label("LineText"), Is.EqualTo("BUILD IT TO REACH OLD BRIDGE"));
            BuildStraightCanyon(expedition);

            yield return LoadStation(expedition);
            yield return Click("WorkshopButton");
            yield return Settle();
            Assert.That(Label("LineText"), Is.EqualTo("OLD BRIDGE IS OPEN"));
            Assert.That(InScene<MenuButton>("CanyonButton").interactable, Is.False);
            yield return Tap(Keyboard.escapeKey);
            yield return Settle();

            yield return Click("DepartButton");
            yield return Settle();
            yield return ClickStation("OLD BRIDGE");
            Assert.That(InScene<MenuButton>("RouteMapDepartButton").interactable, Is.True);
            Assert.That(InScene<Graphic>("BuildHint").enabled, Is.False);
        }

        private static void BuildStraightCanyon(Expedition expedition)
        {
            var canyon = new TrackMap(new[] { "." }, 0, 0);
            canyon.SetTrack(new GridCell(0, 0), TrackSides.EastWest);
            expedition.CloseLinesUntilBuilt(canyon, new[] { 8, 9, 10 });
            Assert.That(expedition.TryOpenCanyon(), Is.True);
        }

        private IEnumerator VisitCanyon()
        {
            yield return Click("CanyonButton");
            yield return WaitForScene(SceneNames.World);
            Assert.That(InScene<TrackEditorMode>().IsEditing, Is.True);
        }

        private IEnumerator ClickCell(TrackEditorView editor, GridCell cell)
        {
            Vector3 center = editor.transform.TransformPoint(editor.CenterOf(cell));
            Set(Mouse.position, (Vector2)InScene<Camera>("CanyonCamera").WorldToScreenPoint(center));
            yield return null;
            yield return Tap(Mouse.leftButton);
        }
    }
}
