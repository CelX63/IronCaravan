using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class PlatformQueue
    {
        private readonly RingQueue<Passenger> _line;

        public PlatformQueue(int capacity) => _line = new RingQueue<Passenger>(capacity);

        public int WaitingCount { get; private set; }

        public void Arrive(Passenger passenger, float patience)
        {
            if (passenger.IsInLine)
                throw new InvalidOperationException("The passenger is already in line.");
            passenger.Patience = patience;
            passenger.Place = WaitingCount++;
            passenger.IsCancelled = false;
            passenger.IsInLine = true;
            _line.Enqueue(passenger);
        }

        public void Tick(float deltaTime)
        {
            int place = 0;
            for (int i = 0; i < _line.Count; i++)
            {
                Passenger passenger = _line[i];
                if (passenger.IsCancelled)
                    continue;
                passenger.Patience -= deltaTime;
                if (passenger.Patience <= 0f)
                    Cancel(passenger);
                else
                    passenger.Place = place++;
            }
            SkipCancelled();
        }

        public bool TryBoard(out Passenger passenger)
        {
            SkipCancelled();
            if (_line.Count == 0)
            {
                passenger = null;
                return false;
            }
            passenger = LeaveLine();
            WaitingCount--;
            return true;
        }

        private void Cancel(Passenger passenger)
        {
            passenger.IsCancelled = true;
            WaitingCount--;
        }

        private void SkipCancelled()
        {
            while (_line.Count > 0 && _line[0].IsCancelled)
                LeaveLine();
        }

        private Passenger LeaveLine()
        {
            Passenger passenger = _line.Dequeue();
            passenger.IsInLine = false;
            return passenger;
        }
    }
}
