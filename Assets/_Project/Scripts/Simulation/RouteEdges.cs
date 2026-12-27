namespace Game.Simulation
{
    public struct RouteEdges
    {
        private readonly RouteEdge[] _edges;
        private readonly int[] _nextEdge;
        private int _next;

        internal RouteEdges(RouteEdge[] edges, int[] nextEdge, int first)
        {
            _edges = edges;
            _nextEdge = nextEdge;
            _next = first;
            Current = default;
        }

        public RouteEdge Current { get; private set; }

        public RouteEdges GetEnumerator() => this;

        public bool MoveNext()
        {
            if (_next == RouteMap.NoEdge)
                return false;
            Current = _edges[_next];
            _next = _nextEdge[_next];
            return true;
        }
    }
}
