using RepositorioApi.Domain.Entities;
using RepositorioApi.Infrastructure.GitHub.Models;

namespace RepositorioApi.Infrastructure.GitHub
{
    public class GitHubRepositoryClient : IGitHubRepositoryClient
    {
        private readonly HttpClient _httpClient;

        public GitHubRepositoryClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<Repository>> SearchByNameAsync(string name, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return Array.Empty<Repository>();
            }

            var requestUri = $"search/repositories?q={Uri.EscapeDataString(name)}&per_page=20";

            using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<GitHubSearchResponse>(cancellationToken: cancellationToken);

            if (payload?.Items is null || payload.Items.Count == 0)
            {
                return Array.Empty<Repository>();
            }

            return payload.Items.Select(MapToDomain).ToList();
        }

        private static Repository MapToDomain(GitHubRepositoryItem item)
        {
            return new Repository
            {
                Id = item.Id,
                Name = item.Name,
                FullName = item.FullName,
                Description = item.Description ?? string.Empty,
                Url = item.HtmlUrl,
                Stars = item.StargazersCount,
                Forks = item.ForksCount,
                Watchers = item.WatchersCount
            };
        }
    }
}
