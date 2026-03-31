using _01_Entities.Core;
using _02_DataAccess.Context;
using _02_DataAccess.Repositories.Interfaces;

namespace _02_DataAccess.Repositories.Implementations;

public class StaticSectionRepository : GenericRepository<StaticSection>, IStaticSectionRepository
{
    public StaticSectionRepository(FirestoreContext context) : base(context, "StaticSections")
    {
    }
}
