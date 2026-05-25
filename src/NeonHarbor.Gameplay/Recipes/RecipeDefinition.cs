using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Recipes;

public sealed class RecipeDefinition : IStableDefinition
{
    public string Id { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string StationTypeId { get; init; } = string.Empty;

    public int DurationSeconds { get; init; }

    public string OperatorRole { get; init; } = string.Empty;

    public List<RecipeItemStack> Inputs { get; init; } = new();

    public List<RecipeItemStack> Outputs { get; init; } = new();
}

public sealed record RecipeItemStack(string ItemId, int Quantity);
