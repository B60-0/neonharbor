using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Customers
{
    public sealed class CustomerState
    {
        public CustomerState(string customerId)
        {
            CustomerId = StableId.Require(customerId, nameof(customerId));
        }

        public string CustomerId { get; }
        public bool HasContact { get; set; }
        public bool HasReceivedFreeSample { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsBlocked { get; set; }
        public double Relationship { get; set; }
        public double Dependence { get; set; }
        public int OrdersGeneratedThisWeek { get; set; }
        public int LastOrderWeek { get; set; }
        public long LastOrderWindowStartWorldMinute { get; set; } = -1L;

        public void AddRelationship(double delta)
        {
            Relationship = CustomerMath.Clamp01(Relationship + delta);
        }

        public void AddDependence(double delta)
        {
            Dependence = CustomerMath.Clamp01(Dependence + delta);
        }
    }
}
