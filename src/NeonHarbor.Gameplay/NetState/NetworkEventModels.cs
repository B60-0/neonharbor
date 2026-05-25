using System.Collections.Generic;

namespace NeonHarbor.Gameplay.NetState;

public sealed class InventoryTransactionNetEvent
{
    public string SourceContainerId { get; init; } = string.Empty;

    public string TargetContainerId { get; init; } = string.Empty;

    public int SourceSlotIndex { get; init; }

    public int QuantityMoved { get; init; }
}

public sealed class StationTimerNetEvent
{
    public string StationId { get; init; } = string.Empty;

    public string? RecipeId { get; init; }

    public string State { get; init; } = string.Empty;

    public int RemainingSeconds { get; init; }
}

public sealed class CustomerOrderGeneratedNetEvent
{
    public string OrderId { get; init; } = string.Empty;

    public string CustomerId { get; init; } = string.Empty;

    public string ProductId { get; init; } = string.Empty;

    public int Budget { get; init; }

    public long CreatedWorldMinute { get; init; }

    public long ExpiresWorldMinute { get; init; }
}

public sealed class BrokerSaleNetEvent
{
    public string BrokerId { get; init; } = string.Empty;

    public int UnitsSold { get; init; }

    public int GrossRevenue { get; init; }

    public int BrokerCut { get; init; }

    public int PlayerEarnings { get; init; }
}

public sealed class VehicleCargoNetEvent
{
    public string VehicleId { get; init; } = string.Empty;

    public string OwnerEntityId { get; init; } = string.Empty;

    public string CargoContainerId { get; init; } = string.Empty;

    public string? DriverPeerId { get; init; }
}

public sealed class PoliceStateNetEvent
{
    public string DistrictId { get; init; } = string.Empty;

    public string SubjectId { get; init; } = string.Empty;

    public string StateId { get; init; } = string.Empty;

    public int WantedLevel { get; init; }
}

public sealed class PropertyStateNetEvent
{
    public string PropertyId { get; init; } = string.Empty;

    public string MutationId { get; init; } = string.Empty;

    public IReadOnlyList<string> AffectedObjectIds { get; init; } = new List<string>();
}

public sealed class SaveStateNetEvent
{
    public string SaveSlot { get; init; } = string.Empty;

    public int SaveSchemaVersion { get; init; }

    public long SavedAtWorldMinute { get; init; }
}
