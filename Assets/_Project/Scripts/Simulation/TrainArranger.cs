using Game.Collections;

namespace Game.Simulation
{
    public static class TrainArranger
    {
        private const int LocomotiveId = -1;

        public static void PutHeavyWagonsFirst(ExpeditionTrain train)
        {
            var chain = new TrainChain();
            chain.Attach(new WagonState { Id = LocomotiveId });
            for (int i = 0; i < train.WagonCount; i++)
                chain.Attach(new WagonState { Id = i, Mass = train.WagonAt(i).Weight });
            chain.AutoArrange();

            var order = new RingQueue<int>(train.WagonCount + 1);
            for (DLNode<WagonState> wagon = chain.Head.Next; wagon != null; wagon = wagon.Next)
                order.Enqueue(wagon.Value.Id);
            train.Keep(order);
        }
    }
}
