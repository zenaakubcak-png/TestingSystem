using System.Collections.Generic;

namespace TestingSystem.Domain.Interfaces
{
    /// <summary>
    /// Реалiзацiя: TestCatalog виконує цей контракт.
    /// </summary>
    public interface ISearchable
    {
        IEnumerable<string> SearchTests(string keyword);
    }
}
