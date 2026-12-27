using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class RouteMapPresenter : MonoBehaviour
    {
        [Header("Screen")]
        [SerializeField] private UIScreen mapScreen;
        [SerializeField] private RouteMapView view;

        [Header("World")]
        [SerializeField] private GameScreens screens;
        [SerializeField] private TrainFollowView train;
        [SerializeField] private TrackEditorMode editorMode;
        [SerializeField] private StormClock stormClock;
        [SerializeField] private InputActionReference openAction;

        [Header("Data")]
        [SerializeField] private RouteMapDefinition map;

        private FastestRoute _route;
        private int _destination;

        private void OnEnable()
        {
            openAction.action.performed += OpenMap;
            openAction.action.Enable();
            view.DestinationChanged += ShowRouteTo;
            view.BackRequested += screens.Back;
        }

        private void Start()
        {
            _route = new FastestRoute(map.CreateMap(), stormClock.Weather);
            _destination = map.FirstDestination;
        }

        private void OnDisable()
        {
            openAction.action.performed -= OpenMap;
            openAction.action.Disable();
            view.DestinationChanged -= ShowRouteTo;
            view.BackRequested -= screens.Back;
        }

        private void OpenMap(InputAction.CallbackContext _)
        {
            if (screens.IsOpen || editorMode.IsEditing || train.IsRewinding)
                return;
            ShowRouteTo(_destination);
            screens.Open(mapScreen);
        }

        private void ShowRouteTo(int destination)
        {
            _destination = destination;
            _route.Find(new StationId(map.StartStation), new StationId(destination));
            view.Show(map, stormClock.Weather, _route, destination);
        }
    }
}
