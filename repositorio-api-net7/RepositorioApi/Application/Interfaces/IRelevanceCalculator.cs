using RepositorioApi.Domain.Entities;

namespace RepositorioApi.Application.Interfaces
{
    public interface IRelevanceCalculator
    {
        double Calculate(Repository repository);
    }
}