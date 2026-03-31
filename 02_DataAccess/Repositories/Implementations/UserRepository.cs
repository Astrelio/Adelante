using _01_Entities.Core;
using _02_DataAccess.Context;
using _02_DataAccess.Repositories.Interfaces;

namespace _02_DataAccess.Repositories.Implementations;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(FirestoreContext context) : base(context, "Users")
    {
    }
}
