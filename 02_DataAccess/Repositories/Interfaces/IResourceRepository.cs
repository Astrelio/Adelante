using _01_Entities.Core;

namespace _02_DataAccess.Repositories.Interfaces;

public interface IResourceRepository : IGenericRepository<Resource>
{
    // e.g., Task<IEnumerable<Resource>> GetResourcesByTypeAsync(ResourceType type);
}
