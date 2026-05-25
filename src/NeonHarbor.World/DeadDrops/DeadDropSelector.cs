using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.World.DeadDrops;

public sealed class DeadDropSelector
{
    private readonly IReadOnlyList<DeadDropDefinition> definitions;

    public DeadDropSelector(IEnumerable<DeadDropDefinition> definitions)
    {
        this.definitions = definitions.ToArray();
    }

    public DeadDropDefinition? SelectCandidate(DeadDropSelectionRequest request)
    {
        IEnumerable<DeadDropDefinition> candidates = definitions
            .Where(drop => drop.Enabled && drop.AllowsSupplier(request.SupplierId));

        if (request.RequiredDeadDropId is StableId requiredDeadDropId)
        {
            candidates = candidates.Where(drop => drop.Id == requiredDeadDropId);
        }

        if (request.PreferredDistrictId is StableId districtId)
        {
            DeadDropDefinition? districtCandidate = candidates.FirstOrDefault(drop => drop.DistrictId == districtId);
            if (districtCandidate is not null)
            {
                return districtCandidate;
            }
        }

        return candidates.FirstOrDefault();
    }
}
