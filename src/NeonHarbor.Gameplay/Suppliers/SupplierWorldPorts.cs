using System.Collections.Generic;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Suppliers;

public interface ISupplierDeadDropSelector
{
    SupplierDeadDropCandidate? SelectDeadDrop(SupplierDeadDropRequest request);
}

public interface ISupplierMapMarkerSink
{
    void UpsertSupplierDropMarker(SupplierDropMapMarker marker);
}

public sealed record SupplierDeadDropRequest(
    StableId SupplierId,
    StableId? PreferredDistrictId,
    IReadOnlyList<SupplierOrderLine> Lines,
    StableId? RequiredDeadDropId = null);

public sealed record SupplierDeadDropCandidate(
    StableId DeadDropId,
    StableId DistrictId,
    float X,
    float Y,
    float Z);

public sealed record SupplierDropMapMarker(
    StableId MarkerId,
    StableId OrderId,
    StableId DeadDropId,
    StableId SupplierId,
    StableId DistrictId,
    string Label,
    GameTimestamp ReadyAt,
    float X,
    float Y,
    float Z);
