using Domain.Entities;

namespace Recipe.Application.Interfaces;

public interface IRecipeRepository
{
    Task AddAsync(Domain.Entities.Recipe recipe, CancellationToken cancellationToken = default);

    Task<Domain.Entities.Recipe?> GetByIdAsync(Guid id, bool asNoTracking = true, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Domain.Entities.Recipe>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}