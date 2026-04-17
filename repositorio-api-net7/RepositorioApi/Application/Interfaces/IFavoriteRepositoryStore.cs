using RepositorioApi.Domain.Entities;

namespace RepositorioApi.Application.Interfaces
{
    public interface IFavoriteRepositoryStore
    {
        Task AddAsync(Repository repository, CancellationToken cancellationToken);
        Task RemoveAsync(long repositoryId, CancellationToken cancellationToken);
        Task<IReadOnlyList<Repository>> GetAllAsync(CancellationToken cancellationToken);
        Task<bool> ExistsAsync(long repositoryId, CancellationToken cancellationToken);
    }
}
