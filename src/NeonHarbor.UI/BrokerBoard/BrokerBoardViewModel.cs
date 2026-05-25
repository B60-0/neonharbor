using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Brokers;

namespace NeonHarbor.UI.BrokerBoard
{
    public sealed class BrokerBoardViewModel
    {
        private readonly BrokerService brokerService;
        private readonly Dictionary<string, BrokerDefinition> definitions;
        private readonly Dictionary<string, BrokerState> states;

        public BrokerBoardViewModel(IEnumerable<BrokerDefinition> definitions, IEnumerable<BrokerState> states, BrokerService? brokerService = null)
        {
            this.brokerService = brokerService ?? new BrokerService();
            this.definitions = definitions.ToDictionary(definition => definition.BrokerId);
            this.states = states.ToDictionary(state => state.BrokerId);
        }

        public IReadOnlyList<BrokerBoardBrokerRow> Rows
        {
            get
            {
                return definitions.Values
                    .OrderBy(definition => definition.DistrictId)
                    .ThenBy(definition => definition.DisplayName)
                    .Select(BuildRow)
                    .ToList();
            }
        }

        public BrokerActionResult Hire(string brokerId, int playerCash)
        {
            return brokerService.Hire(GetDefinition(brokerId), GetState(brokerId), playerCash);
        }

        public BrokerActionResult AssignCustomer(string brokerId, string customerId)
        {
            return brokerService.AssignCustomer(GetDefinition(brokerId), GetState(brokerId), customerId);
        }

        public BrokerActionResult UnassignCustomer(string brokerId, string customerId)
        {
            return brokerService.UnassignCustomer(GetDefinition(brokerId), GetState(brokerId), customerId);
        }

        public BrokerActionResult CollectCash(string brokerId)
        {
            return brokerService.CollectCash(GetDefinition(brokerId), GetState(brokerId));
        }

        private BrokerBoardBrokerRow BuildRow(BrokerDefinition definition)
        {
            BrokerState state = GetState(definition.BrokerId);
            return new BrokerBoardBrokerRow(
                definition.BrokerId,
                definition.DisplayName,
                definition.DistrictId,
                state.IsHired,
                definition.HireCost,
                state.AssignedCustomerIds.Count,
                definition.CustomerCap,
                state.Inventory.Sum(stack => stack.SaleUnitCount),
                state.Inventory.Count,
                definition.InventorySlots,
                state.StoredCash);
        }

        private BrokerDefinition GetDefinition(string brokerId)
        {
            return definitions[brokerId];
        }

        private BrokerState GetState(string brokerId)
        {
            if (!states.TryGetValue(brokerId, out BrokerState? state))
            {
                state = new BrokerState(brokerId);
                states.Add(brokerId, state);
            }

            return state;
        }
    }
}
