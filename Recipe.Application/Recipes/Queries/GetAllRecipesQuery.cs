using MediatR;
using Recipe.Application.DTOs.Recipes;

namespace Recipe.Application.Recipes.Queries;

public sealed record GetAllRecipesQuery : IRequest<IReadOnlyList<RecipeDto>>;