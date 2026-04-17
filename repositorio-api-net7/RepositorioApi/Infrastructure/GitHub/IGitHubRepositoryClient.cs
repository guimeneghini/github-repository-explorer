using RepositorioApi.Domain.Entities;

namespace RepositorioApi.Infrastructure.GitHub
{
    public interface IGitHubRepositoryClient
    {
        Task<IReadOnlyList<Repository>> SearchByNameAsync(string name, CancellationToken cancellationToken);
    }
}
