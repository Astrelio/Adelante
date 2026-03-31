using _01_Entities.Core;
using _02_DataAccess.Context;
using _02_DataAccess.Repositories.Interfaces;

namespace _02_DataAccess.Repositories.Implementations;

public class ResourceRepository : GenericRepository<Resource>, IResourceRepository
{
    public ResourceRepository(FirestoreContext context) : base(context, "Resources")
    {
    }
}
