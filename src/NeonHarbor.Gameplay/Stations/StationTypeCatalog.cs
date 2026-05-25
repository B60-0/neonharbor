using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Stations;

public sealed class StationTypeCatalog
{
    private readonly Dictionary<StableId, StationDefinition> stationTypes;

    public StationTypeCatalog(IEnumerable<StationDefinition> stationTypes)
    {
        this.stationTypes = new Dictionary<StableId, StationDefinition>();

        foreach (StationDefinition stationType in stationTypes)
        {
            var id = new StableId(stationType.Id);
            if (this.stationTypes.ContainsKey(id))
            {
                throw new ArgumentException($"Duplicate station type ID '{stationType.Id}'.", nameof(stationTypes));
            }

            ValidateStationType(stationType);
            this.stationTypes.Add(id, stationType);
        }
    }

    public IReadOnlyDictionary<StableId, StationDefinition> StationTypes => stationTypes;

    public bool TryGet(StableId stationTypeId, out StationDefinition? stationType)
    {
        return stationTypes.TryGetValue(stationTypeId, out stationType);
    }

    public static StationTypeCatalog CreateDefault()
    {
        return new StationTypeCatalog(new[]
        {
            Create("station.grow_pod", "Grow Pod", "Grower", "input.tray", 12, "output.harvest", 12),
            Create("station.drying_rack", "Drying Rack", "Grower", "input.rack", 16, "output.dried", 16),
            Create("station.mixing_bench", "Mixing Bench", "Technician", "input.bowl", 8, "output.mix", 8),
            Create("station.packaging_bench", "Packaging Bench", "Handler", "input.surface", 24, "output.packages", 24),
            Create("station.crate_press", "Crate Press", "Handler", "input.press", 48, "output.crates", 12),
            Create("station.spark_processor", "Spark Processor", "Technician", "input.processor", 10, "output.spark", 10),
            Create("station.spore_bed", "Spore Bed", "Grower", "input.bed", 12, "output.spores", 12),
            Create("station.velvet_kettle", "Velvet Kettle", "Technician", "input.kettle", 10, "output.velvet", 10)
        });
    }

    private static StationDefinition Create(
        string id,
        string displayName,
        string operatorRole,
        string inputSlotId,
        int inputCapacity,
        string outputSlotId,
        int outputCapacity)
    {
        return new StationDefinition
        {
            Id = id,
            DisplayName = displayName,
            OperatorRole = operatorRole,
            InputSlots = { new StationSlotDefinition(inputSlotId, inputCapacity) },
            OutputSlots = { new StationSlotDefinition(outputSlotId, outputCapacity) }
        };
    }

    private static void ValidateStationType(StationDefinition stationType)
    {
        _ = new StableId(stationType.Id);

        if (string.IsNullOrWhiteSpace(stationType.DisplayName))
        {
            throw new ArgumentException($"Station type '{stationType.Id}' is missing display name.");
        }

        if (string.IsNullOrWhiteSpace(stationType.OperatorRole))
        {
            throw new ArgumentException($"Station type '{stationType.Id}' is missing operator role.");
        }

        if (stationType.InputSlots.Count == 0 || stationType.OutputSlots.Count == 0)
        {
            throw new ArgumentException($"Station type '{stationType.Id}' must declare input and output slots.");
        }

        foreach (StationSlotDefinition slot in stationType.InputSlots.Concat(stationType.OutputSlots))
        {
            _ = new StableId(slot.SlotId);
            if (slot.Capacity < 0)
            {
                throw new ArgumentException($"Station type '{stationType.Id}' has a slot with negative capacity.");
            }
        }

        foreach (string recipeId in stationType.SupportedRecipeIds)
        {
            _ = new StableId(recipeId);
        }
    }
}
