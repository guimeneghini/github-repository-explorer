using RepositorioApi.Application.Interfaces;
using RepositorioApi.Domain.Entities;

namespace RepositorioApi.Application.Services
{
    public class RelevanceCalculator : IRelevanceCalculator
    {
        public double Calculate(Repository repository)
        {
            // Relevance follows strict priority order:
            // 1. More stars always wins.
            // 2. If stars tie, more forks wins.
            // 3. If forks also tie, more watchers wins.
            // The endpoint applies this ordering directly to avoid precision issues.
            // This numeric value is kept only as a simple derived indicator.
            return repository.Stars + (repository.Forks / 1_000d) + (repository.Watchers / 1_000_000d);
        }
    }
}
