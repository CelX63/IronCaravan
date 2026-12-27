using System;
using Game.Simulation;

namespace Game.Runtime
{
    public interface IGameScene
    {
        event Action Finished;

        void Begin(Expedition expedition);
    }
}
