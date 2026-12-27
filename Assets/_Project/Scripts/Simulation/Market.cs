using Game.Collections;

namespace Game.Simulation
{
    public sealed class Market
    {
        private readonly Expedition _expedition;
        private readonly PriceBook _prices;
        private readonly StationId _city;
        private readonly ArrayStack<CargoItem> _byValue;

        public Market(Expedition expedition, PriceBook prices)
        {
            _expedition = expedition;
            _prices = prices;
            _city = expedition.City;
            _byValue = new ArrayStack<CargoItem>(prices.GoodsCount);
            Board = new MarketBoard(prices.GoodsCount);
            for (int good = 0; good < prices.GoodsCount; good++)
                Board.Add(prices.ItemIn(_city, good));
        }

        public MarketBoard Board { get; }
        public int Gold => _expedition.Gold;
        public ExpeditionTrain Train => _expedition.Train;

        public bool CanAutoLoad
        {
            get
            {
                for (int row = 0; row < Board.Count; row++)
                    if (IsWorthLoading(Board[row]))
                        return true;
                return false;
            }
        }

        public PriceLevel LevelOf(CargoItem item) => _prices.LevelIn(_city, item.Id);

        public TradeState StateOf(CargoItem item)
        {
            if (Train.Carries(item))
                return TradeState.CanSell;
            if (Gold < item.Price)
                return TradeState.NoGold;
            return Train.HasRoomFor(item) ? TradeState.CanBuy : TradeState.NoRoom;
        }

        public bool TryTrade(CargoItem item)
        {
            TradeState state = StateOf(item);
            if (state == TradeState.CanSell)
                Sell(item);
            else if (state == TradeState.CanBuy)
                Buy(item);
            else
                return false;
            return true;
        }

        public void SellAll()
        {
            for (int row = 0; row < Board.Count; row++)
                if (Train.Carries(Board[row]))
                    Sell(Board[row]);
        }

        public void AutoLoad()
        {
            Board.StackByValue(_byValue);
            while (_byValue.TryPop(out CargoItem item))
                if (IsWorthLoading(item))
                    Buy(item);
        }

        private bool IsWorthLoading(CargoItem item) =>
            LevelOf(item) != PriceLevel.High && StateOf(item) == TradeState.CanBuy;

        private void Buy(CargoItem item)
        {
            Train.Load(item);
            _expedition.Trade(-item.Price);
        }

        private void Sell(CargoItem item)
        {
            Train.Unload(item);
            _expedition.Trade(item.Price);
        }
    }
}
