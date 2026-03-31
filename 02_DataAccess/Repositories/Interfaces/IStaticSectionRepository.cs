using _01_Entities.Core;

namespace _02_DataAccess.Repositories.Interfaces;

public interface IStaticSectionRepository : IGenericRepository<StaticSection>
{
    // e.g., Task<StaticSection?> GetByKeyAsync(string key);
}
