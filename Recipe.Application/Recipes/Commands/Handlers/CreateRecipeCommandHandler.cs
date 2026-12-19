using Domain.Entities;
using Domain.ValueObjects;
using MediatR;
using Recipe.Application.Interfaces;

namespace Recipe.Application.Recipes.Commands.Handlers;

public sealed class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, Guid>
{
    private readonly IRecipeRepository _recipeRepository;

    public CreateRecipeCommandHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<Guid> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        var ingredients = request.Ingredients.Select(x =>
        (
            x.Name,
            Quantity.Create(x.Quantity),
            MeasurementUnit.Create(x.MeasurementUnit)
        ));

        var recipe = Domain.Entities.Recipe.Create(request.Title, request.Description, ingredients);

        await _recipeRepository.AddAsync(recipe, cancellationToken);

        await _recipeRepository.SaveChangesAsync(cancellationToken);

        return recipe.Id;
    }
}