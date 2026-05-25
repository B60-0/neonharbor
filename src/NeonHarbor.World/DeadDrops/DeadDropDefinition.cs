using System.Collections.Generic;
using NeonHarbor.Core.Contracts;
using NeonHarbor.World.Districts;

namespace NeonHarbor.World.DeadDrops;

public sealed record DeadDropDefinition(
    StableId Id,
    StableId DistrictId,
    string DisplayName,
    MapCoordinate Coordinate,
    bool Enabled = true,
    IReadOnlySet<StableId>? AllowedSupplierIds = null)
{
    public bool AllowsSupplier(StableId supplierId)
    {
        return AllowedSupplierIds is null || AllowedSupplierIds.Count == 0 || AllowedSupplierIds.Contains(supplierId);
    }
}

public sealed record DeadDropSelectionRequest(
    StableId SupplierId,
    StableId? PreferredDistrictId,
    StableId? RequiredDeadDropId = null);
