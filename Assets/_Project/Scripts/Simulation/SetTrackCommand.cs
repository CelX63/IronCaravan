namespace Game.Simulation
{
    public sealed class SetTrackCommand : IEditorCommand
    {
        private readonly TrackMap _map;
        private readonly GridCell _cell;
        private readonly TrackSides _track;
        private readonly TrackSides _previousTrack;

        public SetTrackCommand(TrackMap map, GridCell cell, TrackSides track)
        {
            _map = map;
            _cell = cell;
            _track = track;
            _previousTrack = map.TrackAt(cell);
        }

        public void Execute() => _map.SetTrack(_cell, _track);

        public void Undo() => _map.SetTrack(_cell, _previousTrack);
    }
}
