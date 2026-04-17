using RepositorioApi.Application.Services;
using RepositorioApi.Domain.Entities;

namespace RepositorioApi.Tests.Application.Services;

public class RelevanceCalculatorTests
{
    [Fact]
    public void Calculate_ReturnsZero_WhenRepositoryHasNoMetrics()
    {
        var sut = new RelevanceCalculator();
        var repository = new Repository();

        var score = sut.Calculate(repository);

        Assert.Equal(0d, score);
    }

    [Fact]
    public void Calculate_GivesMoreWeightToStarsThanForksAndWatchers()
    {
        var sut = new RelevanceCalculator();
        var starHeavy = new Repository { Stars = 100, Forks = 0, Watchers = 0 };
        var forkHeavy = new Repository { Stars = 0, Forks = 100, Watchers = 0 };
        var watcherHeavy = new Repository { Stars = 0, Forks = 0, Watchers = 100 };

        var starScore = sut.Calculate(starHeavy);
        var forkScore = sut.Calculate(forkHeavy);
        var watcherScore = sut.Calculate(watcherHeavy);

        Assert.True(starScore > forkScore);
        Assert.True(forkScore > watcherScore);
    }

    [Fact]
    public void Calculate_PrioritizesForks_WhenStarsTie()
    {
        var sut = new RelevanceCalculator();
        var lowerForks = new Repository { Stars = 100, Forks = 10, Watchers = 999 };
        var higherForks = new Repository { Stars = 100, Forks = 11, Watchers = 0 };

        var lowerScore = sut.Calculate(lowerForks);
        var higherScore = sut.Calculate(higherForks);

        Assert.True(higherScore > lowerScore);
    }

    [Fact]
    public void Calculate_PrioritizesWatchers_WhenStarsAndForksTie()
    {
        var sut = new RelevanceCalculator();
        var lowerWatchers = new Repository { Stars = 100, Forks = 10, Watchers = 4 };
        var higherWatchers = new Repository { Stars = 100, Forks = 10, Watchers = 5 };

        var lowerScore = sut.Calculate(lowerWatchers);
        var higherScore = sut.Calculate(higherWatchers);

        Assert.True(higherScore > lowerScore);
    }
}
