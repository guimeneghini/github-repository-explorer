namespace RepositorioApi.Application.DTOs
{
    public class FavoriteRepositoryRequest
    {
        public long Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Url { get; init; } = string.Empty;
        public int Stars { get; init; }
        public int Forks { get; init; }
        public int Watchers { get; init; }
    }
}
