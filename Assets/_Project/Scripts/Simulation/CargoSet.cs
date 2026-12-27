using System;

namespace Game.Simulation
{
    public readonly struct CargoSet
    {
        public const int Capacity = 32;

        private readonly int _bits;

        private CargoSet(int bits) => _bits = bits;

        public bool Contains(int id) => (_bits & BitOf(id)) != 0;

        public CargoSet With(int id) => new(_bits | BitOf(id));

        public CargoSet Without(int id) => new(_bits & ~BitOf(id));

        private static int BitOf(int id)
        {
            if (id < 0 || id >= Capacity)
                throw new ArgumentOutOfRangeException(nameof(id));
            return 1 << id;
        }
    }
}
