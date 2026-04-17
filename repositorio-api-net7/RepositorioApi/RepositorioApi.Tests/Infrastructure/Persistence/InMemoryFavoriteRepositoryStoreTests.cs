using RepositorioApi.Domain.Entities;
using RepositorioApi.Infrastructure.Persistence;

namespace RepositorioApi.Tests.Infrastructure.Persistence;

public class InMemoryFavoriteRepositoryStoreTests
{
    [Fact]
    public async Task AddAsync_ThenGetAllAsync_ReturnsStoredRepositories()
    {
        var sut = new InMemoryFavoriteRepositoryStore();
        var repository = new Repository { Id = 42, Name = "repo" };

        await sut.AddAsync(repository, CancellationToken.None);
        var favorites = await sut.GetAllAsync(CancellationToken.None);

        var favorite = Assert.Single(favorites);
        Assert.Equal(42, favorite.Id);
        Assert.Equal("repo", favorite.Name);
    }

    [Fact]
    public async Task RemoveAsync_RemovesRepositoryFromStore()
    {
        var sut = new InMemoryFavoriteRepositoryStore();
        await sut.AddAsync(new Repository { Id = 10, Name = "to-remove" }, CancellationToken.None);

        await sut.RemoveAsync(10, CancellationToken.None);

        var favorites = await sut.GetAllAsync(CancellationToken.None);
        Assert.Empty(favorites);
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrueOnlyForStoredRepository()
    {
        var sut = new InMemoryFavoriteRepositoryStore();
        await sut.AddAsync(new Repository { Id = 7, Name = "known" }, CancellationToken.None);

        var existing = await sut.ExistsAsync(7, CancellationToken.None);
        var missing = await sut.ExistsAsync(8, CancellationToken.None);

        Assert.True(existing);
        Assert.False(missing);
    }
}
