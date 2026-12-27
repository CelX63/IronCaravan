using System;

namespace Game.Simulation
{
    public sealed class Weather
    {
        private const float Clear = 1f;

        private readonly float[] _factors;

        public Weather(int lineCount)
        {
            _factors = new float[lineCount];
            Array.Fill(_factors, Clear);
        }

        public float Factor(RouteEdge edge) => FactorOn(edge.Line);

        public float FactorOn(int line) => _factors[line];

        public bool IsClosed(RouteEdge edge) => float.IsPositiveInfinity(Factor(edge));

        public void Slow(int line, float factor)
        {
            if (!(factor >= Clear))
                throw new ArgumentOutOfRangeException(nameof(factor));
            _factors[line] = factor;
        }

        public void Close(int line) => _factors[line] = float.PositiveInfinity;

        public void CalmDown(int line) => _factors[line] = Clear;
    }
}
