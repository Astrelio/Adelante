using _01_Entities.Core;

namespace _02_DataAccess.Repositories.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    // Specific methods go here. e.g., Task<User?> GetByFirebaseUidAsync(string uid);
}
