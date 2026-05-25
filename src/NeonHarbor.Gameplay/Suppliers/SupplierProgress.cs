using System;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Suppliers;

public sealed class SupplierProgress
{
    public SupplierProgress(StableId supplierId)
    {
        SupplierId = supplierId;
    }

    public StableId SupplierId { get; }

    public int Relationship { get; private set; }

    public bool HasContact { get; private set; }

    public bool MeetupUnlocked { get; private set; }

    public bool DeliveryAppUnlocked { get; private set; }

    public int Debt { get; private set; }

    public void RegisterContact(SupplierDefinition definition)
    {
        HasContact = true;
        RefreshUnlocks(definition);
    }

    public void SetRelationship(SupplierDefinition definition, int relationship)
    {
        Relationship = Math.Max(0, relationship);
        RefreshUnlocks(definition);
    }

    public void AddDebt(int amount)
    {
        if (amount > 0)
        {
            Debt += amount;
        }
    }

    public int PayDebt(int amount)
    {
        if (amount <= 0 || Debt <= 0)
        {
            return 0;
        }

        int paid = Math.Min(amount, Debt);
        Debt -= paid;
        return paid;
    }

    public void Restore(
        SupplierDefinition definition,
        int relationship,
        bool hasContact,
        bool meetupUnlocked,
        bool deliveryAppUnlocked,
        int debt)
    {
        Relationship = Math.Max(0, relationship);
        HasContact = hasContact;
        MeetupUnlocked = meetupUnlocked;
        DeliveryAppUnlocked = deliveryAppUnlocked;
        Debt = Math.Max(0, debt);
        RefreshUnlocks(definition);
    }

    public bool IsSupplierUnlocked(SupplierDefinition definition)
    {
        bool contactSatisfied = !definition.UnlockRequirements.RequiresContact || HasContact;
        return contactSatisfied && Relationship >= definition.UnlockRequirements.MinimumRelationship;
    }

    public int EffectiveOrderLimit(SupplierDefinition definition)
    {
        if (Debt >= definition.DebtPolicy.BlockDebtThreshold)
        {
            return 0;
        }

        int reductionSteps = definition.DebtPolicy.DebtPerLimitReduction <= 0
            ? 0
            : Debt / definition.DebtPolicy.DebtPerLimitReduction;
        int reduction = reductionSteps * Math.Max(0, definition.DebtPolicy.ItemsReducedPerStep);

        return Math.Max(1, definition.OrderPolicy.MaxDeadDropItems - reduction);
    }

    private void RefreshUnlocks(SupplierDefinition definition)
    {
        if (!IsSupplierUnlocked(definition))
        {
            return;
        }

        if (Relationship >= definition.UnlockRequirements.MeetupRelationship)
        {
            MeetupUnlocked = true;
        }

        if (Relationship >= definition.UnlockRequirements.DeliveryAppRelationship)
        {
            DeliveryAppUnlocked = true;
        }
    }
}
