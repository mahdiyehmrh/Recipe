using MediatR;
using Recipe.Application.DTOs.Recipes;

namespace Recipe.Application.Recipes.Queries;

public sealed record GetRecipeByIdQuery(Guid Id) : IRequest<RecipeDetailDto?>;