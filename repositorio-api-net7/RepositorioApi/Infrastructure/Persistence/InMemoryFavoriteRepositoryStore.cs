using RepositorioApi.Application.Interfaces;
using RepositorioApi.Domain.Entities;
using System.Collections.Concurrent;

namespace RepositorioApi.Infrastructure.Persistence
{
    public class InMemoryFavoriteRepositoryStore : IFavoriteRepositoryStore
    {
        private readonly ConcurrentDictionary<long, Repository> _favorites = new();

        public Task AddAsync(Repository repository, CancellationToken cancellationToken)
        {
            _favorites[repository.Id] = repository;
            return Task.CompletedTask;
        }

        public Task RemoveAsync(long repositoryId, CancellationToken cancellationToken)
        {
            _favorites.TryRemove(repositoryId, out _);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Repository>> GetAllAsync(CancellationToken cancellationToken)
        {
            IReadOnlyList<Repository> favorites = _favorites.Values.ToList();
            return Task.FromResult(favorites);
        }

        public Task<bool> ExistsAsync(long repositoryId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_favorites.ContainsKey(repositoryId));
        }
    }
}
