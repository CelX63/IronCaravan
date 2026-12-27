using System;
using Game.Simulation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    public sealed class TrackEditorView : MonoBehaviour
    {
        private static readonly TrackSides[] Pieces =
        {
            TrackSides.EastWest, TrackSides.NorthSouth, TrackSides.NorthEast,
            TrackSides.SouthEast, TrackSides.SouthWest, TrackSides.NorthWest
        };

        [Header("Canyon")]
        [SerializeField] private CanyonDefinition canyon;
        [SerializeField] private Camera canyonCamera;
        [SerializeField] private TrackTileView tilePrefab;
        [SerializeField] private TrackCursorView cursor;
        [SerializeField, Min(0.1f)] private float cellSize = 1.7f;

        [Header("Input")]
        [SerializeField] private InputActionReference pointAction;
        [SerializeField] private InputActionReference layAction;
        [SerializeField] private InputActionReference clearAction;
        [SerializeField] private InputActionReference turnAction;
        [SerializeField] private InputActionReference undoAction;
        [SerializeField] private InputActionReference redoAction;

        private readonly TrackEditHistory _history = new();
        private TrackMap _map;
        private TrackTileView[] _tiles;
        private int _pieceIndex;

        public event Action MapChanged;

        public int TrackLeft => _map.TrackLeft;
        public bool IsRouteOpen => _map.IsRouteOpen();

        private TrackSides SelectedPiece => Pieces[_pieceIndex];

        private void Awake()
        {
            _map = canyon.CreateMap();
            CreateTiles();
        }

        private void OnEnable()
        {
            _map.Changed += RefreshTile;
            layAction.action.performed += LayTrack;
            clearAction.action.performed += ClearTrack;
            turnAction.action.performed += TurnPiece;
            undoAction.action.performed += UndoStep;
            redoAction.action.performed += RedoStep;
            pointAction.action.actionMap.Enable();
        }

        private void Update() => RefreshCursor(FindHoveredCell());

        private void OnDisable()
        {
            _map.Changed -= RefreshTile;
            layAction.action.performed -= LayTrack;
            clearAction.action.performed -= ClearTrack;
            turnAction.action.performed -= TurnPiece;
            undoAction.action.performed -= UndoStep;
            redoAction.action.performed -= RedoStep;
            pointAction.action.actionMap.Disable();
            cursor.Hide();
        }

        public Vector3 CenterOf(GridCell cell) =>
            new((cell.Column + 0.5f) * cellSize, 0f, (cell.Row + 0.5f) * cellSize);

        public TrackSides TrackAt(GridCell cell) => _map.TrackAt(cell);

        private void CreateTiles()
        {
            _tiles = new TrackTileView[_map.Columns * _map.Rows];
            for (int i = 0; i < _tiles.Length; i++)
            {
                var cell = new GridCell(i % _map.Columns, i / _map.Columns);
                _tiles[i] = Instantiate(tilePrefab, transform);
                _tiles[i].transform.localPosition = CenterOf(cell);
                _tiles[i].Show(TrackSides.None, _map.TerrainAt(cell));
            }
        }

        private GridCell FindHoveredCell()
        {
            Ray ray = canyonCamera.ScreenPointToRay(pointAction.action.ReadValue<Vector2>());
            float distanceToGround = (transform.position.y - ray.origin.y) / ray.direction.y;
            Vector3 point = transform.InverseTransformPoint(ray.GetPoint(distanceToGround));
            return new GridCell(Mathf.FloorToInt(point.x / cellSize), Mathf.FloorToInt(point.z / cellSize));
        }

        private void RefreshCursor(GridCell cell)
        {
            bool hasNothingToPreview = !_map.Contains(cell) || _map.TrackAt(cell) == SelectedPiece;
            if (hasNothingToPreview)
                cursor.Hide();
            else
                cursor.Show(CenterOf(cell), SelectedPiece, _map.TerrainAt(cell), _map.CanLay(cell, SelectedPiece));
        }

        private void RefreshTile(GridCell cell)
        {
            _tiles[cell.Row * _map.Columns + cell.Column].Show(_map.TrackAt(cell), _map.TerrainAt(cell));
            MapChanged?.Invoke();
        }

        private void LayTrack(InputAction.CallbackContext _)
        {
            GridCell cell = FindHoveredCell();
            if (_map.CanLay(cell, SelectedPiece))
                _history.Do(new SetTrackCommand(_map, cell, SelectedPiece));
        }

        private void ClearTrack(InputAction.CallbackContext _)
        {
            GridCell cell = FindHoveredCell();
            if (_map.CanClear(cell))
                _history.Do(new SetTrackCommand(_map, cell, TrackSides.None));
        }

        private void TurnPiece(InputAction.CallbackContext _) => _pieceIndex = (_pieceIndex + 1) % Pieces.Length;

        private void UndoStep(InputAction.CallbackContext _) => _history.Undo();

        private void RedoStep(InputAction.CallbackContext _) => _history.Redo();
    }
}
