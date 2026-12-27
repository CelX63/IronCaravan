using Game.Simulation;
using UnityEngine;

namespace Game.Runtime
{
    [CreateAssetMenu(menuName = "Iron Caravan/Workshop")]
    public sealed class WorkshopDefinition : ScriptableObject
    {
        [SerializeField] private BalanceDefinition balance;

        [Header("Prices")]
        [SerializeField, Min(0)] private int cargoWagonPrice = 150;
        [SerializeField, Min(0)] private int armoredWagonPrice = 200;
        [SerializeField, Min(0)] private int trackPrice = 15;
        [SerializeField, Min(0)] private int boilerPrice = 250;

        [Header("Limits")]
        [SerializeField, Min(1)] private int mostWagons = 11;
        [SerializeField, Min(1)] private int mostTracks = 13;
        [SerializeField, Min(1)] private int mostBoilers = 1;

        public Workshop CreateWorkshop(Expedition expedition, PriceBook prices) =>
            new(expedition, CreateOffers(), prices.CheapestIn(expedition.City));

        private WorkshopOffer[] CreateOffers()
        {
            var offers = new WorkshopOffer[4];
            offers[(int)WorkshopPart.CargoWagon] = OfferWagon(WagonKind.Cargo, cargoWagonPrice);
            offers[(int)WorkshopPart.ArmoredWagon] = OfferWagon(WagonKind.Armored, armoredWagonPrice);
            offers[(int)WorkshopPart.Track] = new WorkshopOffer(trackPrice, mostTracks);
            offers[(int)WorkshopPart.Boiler] = new WorkshopOffer(boilerPrice, mostBoilers);
            return offers;
        }

        private WorkshopOffer OfferWagon(WagonKind kind, int price)
        {
            WagonDefinition wagon = balance.WagonOf(kind);
            return new WorkshopOffer(price, mostWagons, wagon.Capacity, wagon.Mass);
        }
    }
}
