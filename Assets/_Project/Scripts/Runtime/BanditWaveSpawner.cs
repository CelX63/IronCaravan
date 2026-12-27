using System;
using Game.Simulation;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Runtime
{
    public sealed class BanditWaveSpawner : MonoBehaviour
    {
        private const int PoolCapacity = 6;

        [SerializeField] private TrainFollowView train;
        [SerializeField] private BanditView banditPrefab;
        [SerializeField] private WaveDefinition[] waves;

        private ObjectPool<BanditView> _pool;
        private WaveSchedule _schedule;
        private BanditView[] _riders = new BanditView[PoolCapacity];
        private int _nextCoupling;
        private bool _isNextOnRight;

        public int RiderCount { get; private set; }

        private void Awake()
        {
            _pool = new ObjectPool<BanditView>(banditPrefab, transform, PoolCapacity);
            _schedule = new WaveSchedule(Array.ConvertAll(waves, wave => wave.CreateWave()));
            _nextCoupling = Random.Range(0, PoolCapacity);
        }

        private void Update()
        {
            if (train.IsRewinding)
                return;
            RideBandits();
            if (train.IsWhole && train.WagonCount > 0)
                CallBandits();
        }

        private void RideBandits()
        {
            for (int i = RiderCount - 1; i >= 0; i--)
            {
                BanditView rider = _riders[i];
                rider.Ride(Time.deltaTime);
                if (!rider.HasLeft)
                    continue;
                _pool.Return(rider);
                _riders[i] = _riders[--RiderCount];
            }
        }

        private void CallBandits()
        {
            _schedule.Tick(Time.deltaTime);
            if (!_schedule.TryTakeBandit(out int wave))
                return;
            if (RiderCount == _riders.Length)
                Array.Resize(ref _riders, RiderCount * 2);
            BanditView rider = _pool.Get();
            rider.Enlist(train, _isNextOnRight);
            _isNextOnRight = !_isNextOnRight;
            rider.Attack(waves[wave], _nextCoupling++ % train.WagonCount);
            _riders[RiderCount++] = rider;
        }
    }
}
