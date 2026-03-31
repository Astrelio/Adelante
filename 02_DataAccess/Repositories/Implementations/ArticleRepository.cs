using _01_Entities.Core;
using _02_DataAccess.Context;
using _02_DataAccess.Repositories.Interfaces;

namespace _02_DataAccess.Repositories.Implementations;

public class ArticleRepository : GenericRepository<Article>, IArticleRepository
{
    public ArticleRepository(FirestoreContext context) : base(context, "Articles")
    {
    }
}
