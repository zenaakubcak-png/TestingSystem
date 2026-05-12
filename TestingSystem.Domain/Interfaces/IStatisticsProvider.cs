using System.Collections.Generic;

namespace TestingSystem.Domain.Interfaces
{
    /// <summary>
    /// Реалiзацiя: TestCatalog виконує цей контракт.
    /// </summary>
    public interface IStatisticsProvider
    {
        IEnumerable<string> GetTestStatistics(string testTitle);
    }
}
