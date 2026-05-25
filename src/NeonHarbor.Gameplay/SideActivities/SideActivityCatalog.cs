using System;
using System.Collections.Generic;

namespace NeonHarbor.Gameplay.SideActivities
{
    public sealed class SideActivityCatalog
    {
        private readonly Dictionary<string, TrashItemDefinition> _trashItems = new Dictionary<string, TrashItemDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, TrashForCashMachineDefinition> _trashMachines = new Dictionary<string, TrashForCashMachineDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, PawnableItemDefinition> _pawnItems = new Dictionary<string, PawnableItemDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, PawnShopDefinition> _pawnShops = new Dictionary<string, PawnShopDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, PickpocketTargetItem> _pickpocketItems = new Dictionary<string, PickpocketTargetItem>(StringComparer.Ordinal);
        private readonly Dictionary<string, CasinoGameDefinition> _casinoGames = new Dictionary<string, CasinoGameDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, GraffitiSpotDefinition> _graffitiSpots = new Dictionary<string, GraffitiSpotDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, VandalizableMachineDefinition> _vandalizableMachines = new Dictionary<string, VandalizableMachineDefinition>(StringComparer.Ordinal);

        public SideActivityCatalog(
            IEnumerable<TrashItemDefinition>? trashItems = null,
            IEnumerable<TrashForCashMachineDefinition>? trashMachines = null,
            IEnumerable<PawnableItemDefinition>? pawnItems = null,
            IEnumerable<PawnShopDefinition>? pawnShops = null,
            IEnumerable<PickpocketTargetItem>? pickpocketItems = null,
            IEnumerable<CasinoGameDefinition>? casinoGames = null,
            IEnumerable<GraffitiSpotDefinition>? graffitiSpots = null,
            IEnumerable<VandalizableMachineDefinition>? vandalizableMachines = null)
        {
            AddAll(_trashItems, trashItems, item => item.Id, "trash item");
            AddAll(_trashMachines, trashMachines, machine => machine.Id, "trash machine");
            AddAll(_pawnItems, pawnItems, item => item.Id, "pawn item");
            AddAll(_pawnShops, pawnShops, shop => shop.Id, "pawn shop");
            AddAll(_pickpocketItems, pickpocketItems, item => item.ItemId, "pickpocket item");
            AddAll(_casinoGames, casinoGames, game => game.Id, "casino game");
            AddAll(_graffitiSpots, graffitiSpots, spot => spot.Id, "graffiti spot");
            AddAll(_vandalizableMachines, vandalizableMachines, machine => machine.Id, "vandalizable machine");
        }

        public IReadOnlyDictionary<string, TrashItemDefinition> TrashItems
        {
            get { return _trashItems; }
        }

        public IReadOnlyDictionary<string, TrashForCashMachineDefinition> TrashMachines
        {
            get { return _trashMachines; }
        }

        public IReadOnlyDictionary<string, PawnableItemDefinition> PawnItems
        {
            get { return _pawnItems; }
        }

        public IReadOnlyDictionary<string, PawnShopDefinition> PawnShops
        {
            get { return _pawnShops; }
        }

        public IReadOnlyDictionary<string, PickpocketTargetItem> PickpocketItems
        {
            get { return _pickpocketItems; }
        }

        public IReadOnlyDictionary<string, CasinoGameDefinition> CasinoGames
        {
            get { return _casinoGames; }
        }

        public IReadOnlyDictionary<string, GraffitiSpotDefinition> GraffitiSpots
        {
            get { return _graffitiSpots; }
        }

        public IReadOnlyDictionary<string, VandalizableMachineDefinition> VandalizableMachines
        {
            get { return _vandalizableMachines; }
        }

        public bool TryGetTrashItem(string id, out TrashItemDefinition definition)
        {
            return _trashItems.TryGetValue(id, out definition!);
        }

        public bool TryGetTrashMachine(string id, out TrashForCashMachineDefinition definition)
        {
            return _trashMachines.TryGetValue(id, out definition!);
        }

        public bool TryGetPawnItem(string id, out PawnableItemDefinition definition)
        {
            return _pawnItems.TryGetValue(id, out definition!);
        }

        public bool TryGetPawnShop(string id, out PawnShopDefinition definition)
        {
            return _pawnShops.TryGetValue(id, out definition!);
        }

        public bool TryGetPickpocketItem(string id, out PickpocketTargetItem definition)
        {
            return _pickpocketItems.TryGetValue(id, out definition!);
        }

        public bool TryGetCasinoGame(string id, out CasinoGameDefinition definition)
        {
            return _casinoGames.TryGetValue(id, out definition!);
        }

        public bool TryGetGraffitiSpot(string id, out GraffitiSpotDefinition definition)
        {
            return _graffitiSpots.TryGetValue(id, out definition!);
        }

        public bool TryGetVandalizableMachine(string id, out VandalizableMachineDefinition definition)
        {
            return _vandalizableMachines.TryGetValue(id, out definition!);
        }

        private static void AddAll<T>(
            Dictionary<string, T> target,
            IEnumerable<T>? values,
            Func<T, string> getId,
            string label)
        {
            if (values == null)
            {
                return;
            }

            foreach (T value in values)
            {
                string id = getId(value);
                if (target.ContainsKey(id))
                {
                    throw new InvalidOperationException("Duplicate " + label + " definition '" + id + "'.");
                }

                target.Add(id, value);
            }
        }
    }
}
