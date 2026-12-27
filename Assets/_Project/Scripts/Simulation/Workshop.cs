namespace Game.Simulation
{
    public sealed class Workshop
    {
        private readonly Expedition _expedition;
        private readonly WorkshopOffer[] _offers;
        private readonly int _cheapestGood;

        public Workshop(Expedition expedition, WorkshopOffer[] offers, int cheapestGood)
        {
            _expedition = expedition;
            _offers = offers;
            _cheapestGood = cheapestGood;
        }

        public int Gold => _expedition.Gold;
        public bool IsCanyonOpen => _expedition.IsCanyonOpen;

        public ExpeditionTrain Train => _expedition.Train;

        private bool CannotEarn =>
            Train.SeatCount == 0 && Train.LoadWeight <= 0f
            && Gold < (Train.WagonCount == 0 ? OfferOf(WorkshopPart.CargoWagon).Price : _cheapestGood);

        public int PriceOf(WorkshopPart part) =>
            part == WorkshopPart.ArmoredWagon && CannotEarn ? 0 : OfferOf(part).Price;

        public int OwnedOf(WorkshopPart part) => part switch
        {
            WorkshopPart.CargoWagon => Train.CountOf(WagonKind.Cargo),
            WorkshopPart.ArmoredWagon => Train.CountOf(WagonKind.Armored),
            WorkshopPart.Track => _expedition.TrackTiles,
            _ => _expedition.Boilers
        };

        public PartState StateOf(WorkshopPart part)
        {
            int taken = IsWagon(part) ? Train.WagonCount : OwnedOf(part);
            if (taken >= OfferOf(part).Limit)
                return PartState.Full;
            return Gold < PriceOf(part) ? PartState.NoGold : PartState.CanBuy;
        }

        public bool TryBuy(WorkshopPart part)
        {
            if (StateOf(part) != PartState.CanBuy)
                return false;
            _expedition.Spend(PriceOf(part));
            Deliver(part);
            return true;
        }

        private void Deliver(WorkshopPart part)
        {
            WorkshopOffer offer = OfferOf(part);
            if (part == WorkshopPart.Track)
                _expedition.TrackTiles++;
            else if (part == WorkshopPart.Boiler)
                _expedition.Boilers++;
            else
                Train.AddWagon(KindOf(part), offer.Capacity, offer.Mass);
        }

        private WorkshopOffer OfferOf(WorkshopPart part) => _offers[(int)part];

        private static bool IsWagon(WorkshopPart part) =>
            part is WorkshopPart.CargoWagon or WorkshopPart.ArmoredWagon;

        private static WagonKind KindOf(WorkshopPart part) =>
            part == WorkshopPart.ArmoredWagon ? WagonKind.Armored : WagonKind.Cargo;
    }
}
