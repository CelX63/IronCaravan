using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class PlatformQueue
    {
        private readonly RingQueue<Passenger> _line;
        private readonly EventScheduler<Passenger> _vips;
        private float _time;

        public PlatformQueue(int capacity)
        {
            _line = new RingQueue<Passenger>(capacity);
            _vips = new EventScheduler<Passenger>(capacity);
        }

        public int WaitingCount { get; private set; }

        public void Arrive(Passenger passenger, float patience)
        {
            JoinLine(passenger, patience, isVip: false);
            passenger.Place = WaitingCount - 1;
            _line.Enqueue(passenger);
        }

        public void ArriveVip(Passenger passenger, float patience)
        {
            JoinLine(passenger, patience, isVip: true);
            _vips.Schedule(passenger, _time + patience);
            UpdateVipPlaces();
        }

        public void Tick(float deltaTime)
        {
            _time += deltaTime;
            CancelLateVips(deltaTime);
            UpdateVipPlaces();
            int place = _vips.Count;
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
            if (_vips.TryTakeNext(out passenger))
                passenger.IsInLine = false;
            else if (_line.Count > 0)
                passenger = LeaveLine();
            else
                return false;
            WaitingCount--;
            return true;
        }

        private void JoinLine(Passenger passenger, float patience, bool isVip)
        {
            if (passenger.IsInLine)
                throw new InvalidOperationException("The passenger is already in line.");
            passenger.Patience = patience;
            passenger.IsVip = isVip;
            passenger.IsCancelled = false;
            passenger.IsInLine = true;
            WaitingCount++;
        }

        private void CancelLateVips(float deltaTime)
        {
            while (_vips.TryTakeDue(_time, out Passenger vip))
            {
                Cancel(vip);
                vip.IsInLine = false;
            }
            for (int i = 0; i < _vips.Count; i++)
                _vips[i].Patience -= deltaTime;
        }

        private void UpdateVipPlaces()
        {
            for (int i = 0; i < _vips.Count; i++)
                _vips[i].Place = _vips.CountAhead(i);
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
