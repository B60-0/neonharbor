using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Customers
{
    public sealed class CustomerUnlockService
    {
        public bool RecordContact(CustomerState state)
        {
            state.HasContact = true;
            return RefreshUnlock(state);
        }

        public bool GiveFreeSample(CustomerState state, string sampleProductId)
        {
            StableId.Require(sampleProductId, nameof(sampleProductId));
            state.HasReceivedFreeSample = true;
            return RefreshUnlock(state);
        }

        private static bool RefreshUnlock(CustomerState state)
        {
            bool wasUnlocked = state.IsUnlocked;
            state.IsUnlocked = state.HasContact && state.HasReceivedFreeSample;
            return !wasUnlocked && state.IsUnlocked;
        }
    }
}
