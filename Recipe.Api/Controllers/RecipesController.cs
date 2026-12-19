using MediatR;
using Microsoft.AspNetCore.Mvc;
using Recipe.Application.DTOs.Recipes;
using Recipe.Application.Recipes.Commands;
using Recipe.Application.Recipes.Queries;

namespace Recipe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RecipesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecipesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RecipeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllRecipesQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RecipeDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRecipeByIdQuery(id), cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRecipeCommand command, CancellationToken cancellationToken)
    {
        var recipeId = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = recipeId }, new { id = recipeId });
    }

    [HttpPost("{id:guid}/ingredients")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddIngredient(Guid id, [FromBody] IngredientDto ingredient, CancellationToken cancellationToken)
    {
        var ingredientId = await _mediator.Send(new AddIngredientCommand(id, ingredient), cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new { id = ingredientId });
    }

    [HttpDelete("{id:guid}/ingredients/{ingredientId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveIngredient(Guid id, Guid ingredientId, CancellationToken cancellationToken)
    {
        var removed = await _mediator.Send(new RemoveIngredientCommand(id, ingredientId), cancellationToken);

        if (!removed)
            return NotFound();

        return NoContent();
    }
}