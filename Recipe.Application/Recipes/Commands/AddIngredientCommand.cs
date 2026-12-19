using MediatR;
using Recipe.Application.DTOs.Recipes;

namespace Recipe.Application.Recipes.Commands;

public sealed record AddIngredientCommand(Guid RecipeId, IngredientDto Ingredient) : IRequest<Guid>;