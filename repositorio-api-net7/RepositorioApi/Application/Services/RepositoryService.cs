using RepositorioApi.Application.DTOs;
using RepositorioApi.Application.Interfaces;
using RepositorioApi.Domain.Entities;
using RepositorioApi.Infrastructure.GitHub;

namespace RepositorioApi.Application.Services
{
    public class RepositoryService : IRepositoryService
    {
        private readonly IGitHubRepositoryClient _gitHubRepositoryClient;
        private readonly IFavoriteRepositoryStore _favoriteRepositoryStore;
        private readonly IRelevanceCalculator _relevanceCalculator;

        public RepositoryService(
            IGitHubRepositoryClient gitHubRepositoryClient,
            IFavoriteRepositoryStore favoriteRepositoryStore,
            IRelevanceCalculator relevanceCalculator)
        {
            _gitHubRepositoryClient = gitHubRepositoryClient;
            _favoriteRepositoryStore = favoriteRepositoryStore;
            _relevanceCalculator = relevanceCalculator;
        }

        public async Task<IReadOnlyList<RepositoryResponse>> SearchRepositoriesAsync(string name, CancellationToken cancellationToken)
        {
            var repositories = await _gitHubRepositoryClient.SearchByNameAsync(name, cancellationToken);
            var favoriteIds = await GetFavoriteIdsAsync(cancellationToken);

            return repositories
                .Select(repository => MapToResponse(repository, favoriteIds.Contains(repository.Id), null))
                .ToList();
        }

        public async Task<IReadOnlyList<RepositoryResponse>> GetRelevantRepositoriesAsync(string name, CancellationToken cancellationToken)
        {
            var repositories = await _gitHubRepositoryClient.SearchByNameAsync(name, cancellationToken);
            var favoriteIds = await GetFavoriteIdsAsync(cancellationToken);

            return repositories
                .Select(repository => new
                {
                    Repository = repository,
                    Score = _relevanceCalculator.Calculate(repository)
                })
                .OrderByDescending(x => x.Repository.Stars)
                .ThenByDescending(x => x.Repository.Forks)
                .ThenByDescending(x => x.Repository.Watchers)
                .Select(x => MapToResponse(x.Repository, favoriteIds.Contains(x.Repository.Id), x.Score))
                .ToList();
        }

        public async Task<IReadOnlyList<RepositoryResponse>> GetFavoritesAsync(CancellationToken cancellationToken)
        {
            var favorites = await _favoriteRepositoryStore.GetAllAsync(cancellationToken);

            return favorites
                .Select(repository => MapToResponse(repository, true, null))
                .ToList();
        }

        public async Task AddFavoriteAsync(FavoriteRepositoryRequest request, CancellationToken cancellationToken)
        {
            var repository = new Repository
            {
                Id = request.Id,
                Name = request.Name,
                FullName = request.FullName,
                Description = request.Description,
                Url = request.Url,
                Stars = request.Stars,
                Forks = request.Forks,
                Watchers = request.Watchers
            };

            await _favoriteRepositoryStore.AddAsync(repository, cancellationToken);
        }

        public async Task RemoveFavoriteAsync(long repositoryId, CancellationToken cancellationToken)
        {
            await _favoriteRepositoryStore.RemoveAsync(repositoryId, cancellationToken);
        }

        private async Task<HashSet<long>> GetFavoriteIdsAsync(CancellationToken cancellationToken)
        {
            var favorites = await _favoriteRepositoryStore.GetAllAsync(cancellationToken);
            return favorites.Select(x => x.Id).ToHashSet();
        }

        private static RepositoryResponse MapToResponse(Repository repository, bool isFavorite, double? relevanceScore)
        {
            return new RepositoryResponse
            {
                Id = repository.Id,
                Name = repository.Name,
                FullName = repository.FullName,
                Description = repository.Description,
                Url = repository.Url,
                Stars = repository.Stars,
                Forks = repository.Forks,
                Watchers = repository.Watchers,
                IsFavorite = isFavorite,
                RelevanceScore = relevanceScore
            };
        }
    }
}
