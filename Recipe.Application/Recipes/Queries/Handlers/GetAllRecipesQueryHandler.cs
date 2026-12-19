using MediatR;
using Recipe.Application.DTOs.Recipes;
using Recipe.Application.Interfaces;

namespace Recipe.Application.Recipes.Queries.Handlers;

public sealed class GetAllRecipesQueryHandler : IRequestHandler<GetAllRecipesQuery, IReadOnlyList<RecipeDto>>
{
    private readonly IRecipeRepository _recipeRepository;

    public GetAllRecipesQueryHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<IReadOnlyList<RecipeDto>> Handle(GetAllRecipesQuery request, CancellationToken cancellationToken)
    {
        var recipes = await _recipeRepository.GetAllAsync(cancellationToken);

        return recipes.Select(recipe => new RecipeDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description
        }).ToList();
    }
}