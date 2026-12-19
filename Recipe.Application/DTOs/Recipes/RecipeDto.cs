namespace Recipe.Application.DTOs.Recipes;

public sealed class RecipeDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
}