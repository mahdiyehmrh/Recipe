using MediatR;
using Recipe.Application.DTOs.Recipes;
using Recipe.Application.Interfaces;

namespace Recipe.Application.Recipes.Queries.Handlers;

public sealed class GetRecipeByIdQueryHandler
    : IRequestHandler<GetRecipeByIdQuery, RecipeDetailDto?>
{
    private readonly IRecipeRepository _recipeRepository;

    public GetRecipeByIdQueryHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<RecipeDetailDto?> Handle(GetRecipeByIdQuery request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.Id, asNoTracking: true, cancellationToken);

        if (recipe is null)
            return null;

        return new RecipeDetailDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,

            Ingredients = recipe.Ingredients.Select(ingredient =>
                new IngredientDto
                {
                    Id = ingredient.Id,
                    Name = ingredient.Name,
                    Quantity = ingredient.Quantity.Value,
                    MeasurementUnit = ingredient.MeasurementUnit.Value
                }).ToList()
        };
    }
}