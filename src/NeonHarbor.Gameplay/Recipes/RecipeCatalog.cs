using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Recipes;

public sealed class RecipeCatalog
{
    private readonly Dictionary<StableId, RecipeDefinition> recipes;

    public RecipeCatalog(IEnumerable<RecipeDefinition> recipes)
    {
        this.recipes = new Dictionary<StableId, RecipeDefinition>();

        foreach (RecipeDefinition recipe in recipes)
        {
            var id = new StableId(recipe.Id);
            if (this.recipes.ContainsKey(id))
            {
                throw new ArgumentException($"Duplicate recipe ID '{recipe.Id}'.", nameof(recipes));
            }

            ValidateRecipe(recipe);
            this.recipes.Add(id, recipe);
        }
    }

    public IReadOnlyDictionary<StableId, RecipeDefinition> Recipes => recipes;

    public bool TryGet(StableId recipeId, out RecipeDefinition? recipe)
    {
        return recipes.TryGetValue(recipeId, out recipe);
    }

    private static void ValidateRecipe(RecipeDefinition recipe)
    {
        _ = new StableId(recipe.Id);
        _ = new StableId(recipe.StationTypeId);

        if (string.IsNullOrWhiteSpace(recipe.DisplayName))
        {
            throw new ArgumentException($"Recipe '{recipe.Id}' is missing display name.");
        }

        if (recipe.DurationSeconds < 0)
        {
            throw new ArgumentException($"Recipe '{recipe.Id}' has a negative duration.");
        }

        if (recipe.Inputs.Count == 0)
        {
            throw new ArgumentException($"Recipe '{recipe.Id}' must declare at least one input.");
        }

        if (recipe.Outputs.Count == 0)
        {
            throw new ArgumentException($"Recipe '{recipe.Id}' must declare at least one output.");
        }

        foreach (RecipeItemStack stack in recipe.Inputs.Concat(recipe.Outputs))
        {
            _ = new StableId(stack.ItemId);
            if (stack.Quantity <= 0)
            {
                throw new ArgumentException($"Recipe '{recipe.Id}' has a non-positive stack quantity.");
            }
        }
    }
}
