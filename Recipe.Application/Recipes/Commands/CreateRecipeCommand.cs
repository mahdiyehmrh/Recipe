using MediatR;
using Recipe.Application.DTOs.Recipes;

namespace Recipe.Application.Recipes.Commands;

public sealed record CreateRecipeCommand(string Title, string? Description, List<IngredientDto> Ingredients) : IRequest<Guid>;