using RepositorioApi.Application.DTOs;
using RepositorioApi.Application.Interfaces;
using RepositorioApi.Application.Services;
using RepositorioApi.Domain.Entities;
using RepositorioApi.Infrastructure.GitHub;

namespace RepositorioApi.Tests.Application.Services;

public class RepositoryServiceTests
{
    [Fact]
    public async Task SearchRepositoriesAsync_MapsRepositoriesAndMarksFavorites()
    {
        var repositories = new[]
        {
            CreateRepository(1, "alpha", stars: 30, forks: 10, watchers: 5),
            CreateRepository(2, "beta", stars: 20, forks: 9, watchers: 3)
        };

        var sut = CreateService(
            gitHubRepositories: repositories,
            favoriteRepositories: new[] { repositories[1] });

        var result = await sut.SearchRepositoriesAsync("repo", CancellationToken.None);

        Assert.Collection(
            result,
            first =>
            {
                Assert.Equal(1, first.Id);
                Assert.False(first.IsFavorite);
                Assert.Null(first.RelevanceScore);
            },
            second =>
            {
                Assert.Equal(2, second.Id);
                Assert.True(second.IsFavorite);
                Assert.Null(second.RelevanceScore);
            });
    }

    [Fact]
    public async Task GetRelevantRepositoriesAsync_ReturnsRepositoriesSortedByCalculatedScore()
    {
        var lower = CreateRepository(1, "lower", stars: 10, forks: 5, watchers: 2);
        var higher = CreateRepository(2, "higher", stars: 100, forks: 40, watchers: 20);
        var calculator = new RelevanceCalculator();
        var sut = CreateService(
            gitHubRepositories: new[] { lower, higher },
            favoriteRepositories: new[] { higher },
            relevanceCalculator: calculator);

        var result = await sut.GetRelevantRepositoriesAsync("repo", CancellationToken.None);

        Assert.Collection(
            result,
            first =>
            {
                Assert.Equal(2, first.Id);
                Assert.True(first.IsFavorite);
                Assert.NotNull(first.RelevanceScore);
            },
            second =>
            {
                Assert.Equal(1, second.Id);
                Assert.NotNull(second.RelevanceScore);
            });

        Assert.True(result[0].RelevanceScore > result[1].RelevanceScore);
    }

    [Fact]
    public async Task AddFavoriteAsync_MapsRequestIntoRepositoryBeforePersisting()
    {
        var store = new FakeFavoriteRepositoryStore();
        var request = new FavoriteRepositoryRequest
        {
            Id = 99,
            Name = "repo",
            FullName = "owner/repo",
            Description = "desc",
            Url = "https://example.test/repo",
            Stars = 50,
            Forks = 7,
            Watchers = 8
        };

        var sut = CreateService(store: store);

        await sut.AddFavoriteAsync(request, CancellationToken.None);

        var added = Assert.Single(store.AddedRepositories);
        Assert.Equal(request.Id, added.Id);
        Assert.Equal(request.Name, added.Name);
        Assert.Equal(request.FullName, added.FullName);
        Assert.Equal(request.Description, added.Description);
        Assert.Equal(request.Url, added.Url);
        Assert.Equal(request.Stars, added.Stars);
        Assert.Equal(request.Forks, added.Forks);
        Assert.Equal(request.Watchers, added.Watchers);
    }

    [Fact]
    public async Task GetFavoritesAsync_ReturnsFavoritesAlwaysMarkedAsFavorite()
    {
        var favorites = new[]
        {
            CreateRepository(5, "repo-a", stars: 10, forks: 4, watchers: 2),
            CreateRepository(6, "repo-b", stars: 15, forks: 6, watchers: 3)
        };

        var sut = CreateService(favoriteRepositories: favorites);

        var result = await sut.GetFavoritesAsync(CancellationToken.None);

        Assert.All(result, repository => Assert.True(repository.IsFavorite));
        Assert.All(result, repository => Assert.Null(repository.RelevanceScore));
    }

    [Fact]
    public async Task RemoveFavoriteAsync_ForwardsRepositoryIdToStore()
    {
        var store = new FakeFavoriteRepositoryStore();
        var sut = CreateService(store: store);

        await sut.RemoveFavoriteAsync(123, CancellationToken.None);

        Assert.Equal(123, store.RemovedRepositoryId);
    }

    private static RepositoryService CreateService(
        IReadOnlyList<Repository>? gitHubRepositories = null,
        IReadOnlyList<Repository>? favoriteRepositories = null,
        IRelevanceCalculator? relevanceCalculator = null,
        FakeFavoriteRepositoryStore? store = null)
    {
        var favoriteStore = store ?? new FakeFavoriteRepositoryStore(favoriteRepositories);

        return new RepositoryService(
            new FakeGitHubRepositoryClient(gitHubRepositories),
            favoriteStore,
            relevanceCalculator ?? new RelevanceCalculator());
    }

    private static Repository CreateRepository(long id, string name, int stars, int forks, int watchers)
    {
        return new Repository
        {
            Id = id,
            Name = name,
            FullName = $"owner/{name}",
            Description = $"Description for {name}",
            Url = $"https://example.test/{name}",
            Stars = stars,
            Forks = forks,
            Watchers = watchers
        };
    }

    private sealed class FakeGitHubRepositoryClient : IGitHubRepositoryClient
    {
        private readonly IReadOnlyList<Repository> _repositories;

        public FakeGitHubRepositoryClient(IReadOnlyList<Repository>? repositories)
        {
            _repositories = repositories ?? Array.Empty<Repository>();
        }

        public Task<IReadOnlyList<Repository>> SearchByNameAsync(string name, CancellationToken cancellationToken)
        {
            return Task.FromResult(_repositories);
        }
    }

    private sealed class FakeFavoriteRepositoryStore : IFavoriteRepositoryStore
    {
        private readonly List<Repository> _repositories;

        public FakeFavoriteRepositoryStore(IReadOnlyList<Repository>? repositories = null)
        {
            _repositories = repositories?.ToList() ?? new List<Repository>();
        }

        public List<Repository> AddedRepositories { get; } = new();

        public long? RemovedRepositoryId { get; private set; }

        public Task AddAsync(Repository repository, CancellationToken cancellationToken)
        {
            AddedRepositories.Add(repository);
            _repositories.Add(repository);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(long repositoryId, CancellationToken cancellationToken)
        {
            RemovedRepositoryId = repositoryId;
            _repositories.RemoveAll(repository => repository.Id == repositoryId);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Repository>> GetAllAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Repository>>(_repositories.ToList());
        }

        public Task<bool> ExistsAsync(long repositoryId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_repositories.Any(repository => repository.Id == repositoryId));
        }
    }
}
