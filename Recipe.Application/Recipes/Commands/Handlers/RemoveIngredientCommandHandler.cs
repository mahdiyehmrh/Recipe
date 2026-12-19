using MediatR;
using Recipe.Application.Interfaces;

namespace Recipe.Application.Recipes.Commands.Handlers;

public sealed class RemoveIngredientCommandHandler : IRequestHandler<RemoveIngredientCommand, bool>
{
    private readonly IRecipeRepository _recipeRepository;

    public RemoveIngredientCommandHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<bool> Handle(RemoveIngredientCommand request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.RecipeId, asNoTracking: false, cancellationToken);

        if (recipe is null)
            throw new KeyNotFoundException($"Recipe with ID '{request.RecipeId}' was not found.");

        var removed = recipe.RemoveIngredient(request.IngredientId);

        if (!removed)
            return false;

        await _recipeRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}