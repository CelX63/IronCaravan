using Game.Collections;

namespace Game.Simulation
{
    public sealed class LoadedCargo
    {
        private const int InitialCapacity = 16;

        private readonly ArrayStack<CargoItem> _picked = new(InitialCapacity);
        private string[] _names = new string[InitialCapacity];
        private int _count;

        public float Weight { get; private set; }

        public void Fill(MarketBoard board, float capacity)
        {
            board.AutoLoad(capacity, _picked);
            if (_names.Length < _picked.Count)
                _names = new string[_picked.Count];
            _count = 0;
            Weight = 0f;
            while (_picked.TryPop(out CargoItem item))
            {
                _names[_count++] = item.Name;
                Weight += item.Weight;
            }
        }

        public bool Contains(CargoItem item)
        {
            for (int i = 0; i < _count; i++)
                if (_names[i] == item.Name)
                    return true;
            return false;
        }
    }
}
