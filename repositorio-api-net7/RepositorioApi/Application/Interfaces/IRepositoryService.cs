using RepositorioApi.Application.DTOs;

namespace RepositorioApi.Application.Interfaces
{
    public interface IRepositoryService
    {
        Task<IReadOnlyList<RepositoryResponse>> SearchRepositoriesAsync(string name, CancellationToken cancellationToken);
        Task AddFavoriteAsync(FavoriteRepositoryRequest request, CancellationToken cancellationToken);
        Task RemoveFavoriteAsync(long repositoryId, CancellationToken cancellationToken);
        Task<IReadOnlyList<RepositoryResponse>> GetFavoritesAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<RepositoryResponse>> GetRelevantRepositoriesAsync(string name, CancellationToken cancellationToken);
    }
}
