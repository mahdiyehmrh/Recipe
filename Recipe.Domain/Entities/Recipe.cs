using Domain.ValueObjects;

namespace Domain.Entities;

public sealed class Recipe
{
    private readonly List<Ingredient> _ingredients = new();

    public Guid Id { get; }

    public string Title { get; }

    public string? Description { get; }

    public IReadOnlyCollection<Ingredient> Ingredients => _ingredients.AsReadOnly();

    private Recipe(string title, string? description)
    {
        Id = Guid.NewGuid();
        Title = title.Trim();
        Description = description?.Trim();
    }

    public static Recipe Create(string title, string? description, IEnumerable<(string Name, Quantity Quantity, MeasurementUnit Unit)> ingredients)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Recipe title is required.", nameof(title));

        ArgumentNullException.ThrowIfNull(ingredients);

        var recipe = new Recipe(title, description);

        foreach (var ingredient in ingredients)
        {
            recipe.AddIngredient(ingredient.Name, ingredient.Quantity, ingredient.Unit);
        }

        if (recipe._ingredients.Count == 0)
            throw new InvalidOperationException("A recipe must contain at least one ingredient.");

        return recipe;
    }

    public Ingredient AddIngredient(string name, Quantity quantity, MeasurementUnit unit)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ingredient name is required.", nameof(name));

        var normalizedName = name.Trim();

        var alreadyExists = _ingredients.Any(x => string.Equals(x.Name, normalizedName, StringComparison.OrdinalIgnoreCase));

        if (alreadyExists)
            throw new InvalidOperationException($"Ingredient '{normalizedName}' already exists in this recipe.");

        var ingredient = new Ingredient(normalizedName, quantity, unit);

        _ingredients.Add(ingredient);

        return ingredient;
    }

    public bool RemoveIngredient(Guid ingredientId)
    {
        var ingredient = _ingredients.FirstOrDefault(x => x.Id == ingredientId);

        if (ingredient is null)
            return false;

        _ingredients.Remove(ingredient);

        return true;
    }
}