namespace Game.Runtime
{
    public static class WorldEntry
    {
        private static bool _opensTrackEditor;

        public static void RequestTrackEditor() => _opensTrackEditor = true;

        public static bool TakeTrackEditorRequest()
        {
            bool wasRequested = _opensTrackEditor;
            _opensTrackEditor = false;
            return wasRequested;
        }
    }
}
