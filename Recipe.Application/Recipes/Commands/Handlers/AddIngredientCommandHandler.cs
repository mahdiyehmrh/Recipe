using Domain.ValueObjects;
using MediatR;
using Recipe.Application.Interfaces;

namespace Recipe.Application.Recipes.Commands.Handlers;

public sealed class AddIngredientCommandHandler : IRequestHandler<AddIngredientCommand, Guid>
{
    private readonly IRecipeRepository _recipeRepository;

    public AddIngredientCommandHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<Guid> Handle(AddIngredientCommand request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.RecipeId, asNoTracking: false, cancellationToken);

        if (recipe is null)
            throw new KeyNotFoundException($"Recipe with ID '{request.RecipeId}' was not found.");

        var ingredient = recipe.AddIngredient(request.Ingredient.Name, Quantity.Create(request.Ingredient.Quantity),
            MeasurementUnit.Create(request.Ingredient.MeasurementUnit));

        await _recipeRepository.SaveChangesAsync(cancellationToken);

        return ingredient.Id;
    }
}