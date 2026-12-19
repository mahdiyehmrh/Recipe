using MediatR;

namespace Recipe.Application.Recipes.Commands;

public sealed record RemoveIngredientCommand(Guid RecipeId, Guid IngredientId) : IRequest<bool>;