namespace Recipe.Application.DTOs.Recipes;

public sealed class RecipeDetailDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public IReadOnlyCollection<IngredientDto> Ingredients { get; set; } = Array.Empty<IngredientDto>();
}