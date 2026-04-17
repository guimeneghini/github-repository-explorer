using System.Text.Json.Serialization;

namespace RepositorioApi.Infrastructure.GitHub.Models
{
    public class GitHubSearchResponse
    {
        [JsonPropertyName("items")]
        public List<GitHubRepositoryItem> Items { get; init; } = new();
    }
}
