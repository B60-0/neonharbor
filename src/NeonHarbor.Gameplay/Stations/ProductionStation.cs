using NeonHarbor.Core.Contracts;
using NeonHarbor.Gameplay.Recipes;

namespace NeonHarbor.Gameplay.Stations;

public sealed class ProductionStation
{
    private readonly RecipeCatalog recipes;
    private readonly List<StationInventorySlot> inputSlots;
    private readonly List<StationInventorySlot> outputSlots;
    private readonly List<StationItemStack> pendingOutputs = new();
    private RecipeDefinition? recipe;

    public ProductionStation(string stationId, StationDefinition definition, RecipeCatalog recipes)
    {
        StationId = new StableId(stationId);
        Definition = definition;
        this.recipes = recipes;
        inputSlots = definition.InputSlots.Select(slot => new StationInventorySlot(slot.SlotId, slot.Capacity)).ToList();
        outputSlots = definition.OutputSlots.Select(slot => new StationInventorySlot(slot.SlotId, slot.Capacity)).ToList();
        OperatorRole = definition.OperatorRole;
    }

    private ProductionStation(
        ProductionStationSnapshot snapshot,
        StationDefinition definition,
        RecipeCatalog recipes)
    {
        StationId = new StableId(snapshot.StationId);
        Definition = definition;
        this.recipes = recipes;
        inputSlots = snapshot.InputSlots.Count == 0
            ? definition.InputSlots.Select(slot => new StationInventorySlot(slot.SlotId, slot.Capacity)).ToList()
            : snapshot.InputSlots.Select(StationInventorySlot.FromSnapshot).ToList();
        outputSlots = snapshot.OutputSlots.Count == 0
            ? definition.OutputSlots.Select(slot => new StationInventorySlot(slot.SlotId, slot.Capacity)).ToList()
            : snapshot.OutputSlots.Select(StationInventorySlot.FromSnapshot).ToList();
        pendingOutputs = snapshot.PendingOutputs
            .Select(stack => new StationItemStack(stack.ItemId, stack.Quantity))
            .ToList();
        RecipeId = snapshot.RecipeId is null ? null : new StableId(snapshot.RecipeId);
        OperatorRole = string.IsNullOrWhiteSpace(snapshot.OperatorRole) ? definition.OperatorRole : snapshot.OperatorRole;
        OutputDestinationId = snapshot.OutputDestinationId;
        State = snapshot.State;
        DurationSeconds = snapshot.DurationSeconds;
        RemainingSeconds = snapshot.RemainingSeconds;

        if (RecipeId is StableId recipeId && recipes.TryGet(recipeId, out RecipeDefinition? loadedRecipe))
        {
            recipe = loadedRecipe;
            if (!RecipeMatchesStation(loadedRecipe))
            {
                State = ProductionStationState.Blocked;
            }
        }
        else if (RecipeId is not null)
        {
            State = ProductionStationState.Blocked;
        }
    }

    public StableId StationId { get; }

    public StationDefinition Definition { get; }

    public StableId? RecipeId { get; private set; }

    public string OperatorRole { get; private set; }

    public string? OutputDestinationId { get; private set; }

    public ProductionStationState State { get; private set; } = ProductionStationState.Idle;

    public int DurationSeconds { get; private set; }

    public int RemainingSeconds { get; private set; }

    public IReadOnlyList<StationInventorySlot> InputSlots => inputSlots;

    public IReadOnlyList<StationInventorySlot> OutputSlots => outputSlots;

    public IReadOnlyList<StationItemStack> PendingOutputs => pendingOutputs;

    public void AssignRecipe(StableId recipeId, string? outputDestinationId = null)
    {
        if (outputDestinationId is not null)
        {
            _ = new StableId(outputDestinationId);
        }

        if (!recipes.TryGet(recipeId, out RecipeDefinition? nextRecipe))
        {
            RecipeId = recipeId;
            recipe = null;
            State = ProductionStationState.Blocked;
            return;
        }

        RecipeId = recipeId;
        recipe = nextRecipe;
        OperatorRole = string.IsNullOrWhiteSpace(nextRecipe.OperatorRole) ? Definition.OperatorRole : nextRecipe.OperatorRole;
        OutputDestinationId = outputDestinationId;
        DurationSeconds = nextRecipe.DurationSeconds;
        RemainingSeconds = 0;
        pendingOutputs.Clear();
        RefreshState();
    }

    public bool AddInput(string slotId, string itemId, int quantity)
    {
        bool added = AddToSlot(inputSlots, slotId, new StableId(itemId), quantity);
        RefreshState();
        return added;
    }

    public bool AddOutput(string slotId, string itemId, int quantity)
    {
        bool added = AddToSlot(outputSlots, slotId, new StableId(itemId), quantity);
        RefreshState();
        return added;
    }

    public bool RemoveOutput(string slotId, string itemId, int quantity)
    {
        StationInventorySlot? slot = outputSlots.FirstOrDefault(candidate => candidate.SlotId.Value == slotId);
        bool removed = slot is not null && slot.Remove(new StableId(itemId), quantity);
        RefreshState();
        return removed;
    }

    public StationStepResult StartProcessing()
    {
        RefreshState();
        if (State != ProductionStationState.Ready || recipe is null)
        {
            return new StationStepResult(false, State, "station.not_ready");
        }

        foreach (RecipeItemStack input in recipe.Inputs)
        {
            RemoveFromInputSlots(new StableId(input.ItemId), input.Quantity);
        }

        RemainingSeconds = recipe.DurationSeconds;
        State = ProductionStationState.Processing;

        if (RemainingSeconds == 0)
        {
            return Tick(0);
        }

        return new StationStepResult(true, State);
    }

    public StationStepResult Tick(int elapsedSeconds, IStationInventorySink? outputDestination = null)
    {
        if (elapsedSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
        }

        if (State == ProductionStationState.Processing)
        {
            RemainingSeconds = Math.Max(0, RemainingSeconds - elapsedSeconds);
            if (RemainingSeconds > 0)
            {
                return new StationStepResult(true, State);
            }

            pendingOutputs.Clear();
            if (recipe is null)
            {
                State = ProductionStationState.Blocked;
                return new StationStepResult(false, State, "station.missing_recipe");
            }

            pendingOutputs.AddRange(recipe.Outputs.Select(output => new StationItemStack(output.ItemId, output.Quantity)));
        }

        if (pendingOutputs.Count > 0)
        {
            if (TryPlaceOutputs(outputDestination))
            {
                State = ProductionStationState.Complete;
                return new StationStepResult(true, State);
            }

            State = ProductionStationState.WaitingForOutputSpace;
            return new StationStepResult(false, State, "station.output_full");
        }

        RefreshState();
        return new StationStepResult(true, State);
    }

    public void RefreshState(IStationInventorySink? outputDestination = null)
    {
        if (State == ProductionStationState.Processing || State == ProductionStationState.Blocked)
        {
            return;
        }

        if (pendingOutputs.Count > 0)
        {
            State = ProductionStationState.WaitingForOutputSpace;
            return;
        }

        if (recipe is null)
        {
            State = RecipeId is null ? ProductionStationState.Idle : ProductionStationState.Blocked;
            return;
        }

        if (!RecipeMatchesStation(recipe))
        {
            State = ProductionStationState.Blocked;
            return;
        }

        State = HasInputs(recipe) ? ProductionStationState.Ready : ProductionStationState.WaitingForInputs;
    }

    public ProductionStationSnapshot CreateSnapshot()
    {
        return new ProductionStationSnapshot
        {
            StationId = StationId.Value,
            StationTypeId = Definition.Id,
            RecipeId = RecipeId?.Value,
            OperatorRole = OperatorRole,
            OutputDestinationId = OutputDestinationId,
            State = State,
            DurationSeconds = DurationSeconds,
            RemainingSeconds = RemainingSeconds,
            InputSlots = inputSlots.Select(slot => slot.CreateSnapshot()).ToList(),
            OutputSlots = outputSlots.Select(slot => slot.CreateSnapshot()).ToList(),
            PendingOutputs = pendingOutputs.Select(stack => new StationStackSnapshot
            {
                ItemId = stack.ItemId.Value,
                Quantity = stack.Quantity
            }).ToList()
        };
    }

    public static ProductionStation FromSnapshot(
        ProductionStationSnapshot snapshot,
        StationTypeCatalog stationTypes,
        RecipeCatalog recipes)
    {
        if (!stationTypes.TryGet(new StableId(snapshot.StationTypeId), out StationDefinition? definition) || definition is null)
        {
            throw new ArgumentException($"Unknown station type '{snapshot.StationTypeId}'.", nameof(snapshot));
        }

        return new ProductionStation(snapshot, definition, recipes);
    }

    private bool RecipeMatchesStation(RecipeDefinition candidate)
    {
        if (candidate.StationTypeId != Definition.Id)
        {
            return false;
        }

        return Definition.SupportedRecipeIds.Count == 0 || Definition.SupportedRecipeIds.Contains(candidate.Id);
    }

    private bool HasInputs(RecipeDefinition candidate)
    {
        foreach (RecipeItemStack input in candidate.Inputs)
        {
            var itemId = new StableId(input.ItemId);
            int quantity = inputSlots
                .SelectMany(slot => slot.Stacks)
                .Where(stack => stack.ItemId == itemId)
                .Sum(stack => stack.Quantity);

            if (quantity < input.Quantity)
            {
                return false;
            }
        }

        return true;
    }

    private bool TryPlaceOutputs(IStationInventorySink? outputDestination)
    {
        if (!CanPlaceOutputs(pendingOutputs, outputDestination))
        {
            return false;
        }

        if (outputDestination is not null)
        {
            outputDestination.Add(pendingOutputs);
        }
        else
        {
            foreach (StationItemStack output in pendingOutputs)
            {
                AddToFirstAvailableOutput(output);
            }
        }

        pendingOutputs.Clear();
        return true;
    }

    private bool CanPlaceOutputs(IReadOnlyList<StationItemStack> outputs, IStationInventorySink? outputDestination)
    {
        if (OutputDestinationId is not null)
        {
            return outputDestination is not null &&
                outputDestination.ContainerId == OutputDestinationId &&
                outputDestination.CanAdd(outputs);
        }

        if (outputDestination is not null)
        {
            return outputDestination.CanAdd(outputs);
        }

        int totalAvailable = outputSlots.Sum(slot => slot.Available);
        return outputs.Sum(output => output.Quantity) <= totalAvailable;
    }

    private void AddToFirstAvailableOutput(StationItemStack output)
    {
        int remaining = output.Quantity;
        foreach (StationInventorySlot slot in outputSlots)
        {
            int quantity = Math.Min(remaining, slot.Available);
            if (quantity <= 0)
            {
                continue;
            }

            slot.Add(output.ItemId, quantity);
            remaining -= quantity;

            if (remaining == 0)
            {
                return;
            }
        }
    }

    private void RemoveFromInputSlots(StableId itemId, int quantity)
    {
        int remaining = quantity;
        foreach (StationInventorySlot slot in inputSlots)
        {
            int removable = slot.Stacks.Where(stack => stack.ItemId == itemId).Sum(stack => stack.Quantity);
            int removed = Math.Min(removable, remaining);
            if (removed > 0)
            {
                slot.Remove(itemId, removed);
                remaining -= removed;
            }

            if (remaining == 0)
            {
                return;
            }
        }
    }

    private static bool AddToSlot(IReadOnlyList<StationInventorySlot> slots, string slotId, StableId itemId, int quantity)
    {
        StationInventorySlot? slot = slots.FirstOrDefault(candidate => candidate.SlotId.Value == slotId);
        return slot is not null && slot.Add(itemId, quantity);
    }
}

public sealed record StationStepResult(bool Success, ProductionStationState State, string? Reason = null);
