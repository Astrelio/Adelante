using _01_Entities.Core;

namespace _02_DataAccess.Repositories.Interfaces;

public interface IArticleRepository : IGenericRepository<Article>
{
    // Specific methods go here. e.g., Task<IEnumerable<Article>> GetPublishedArticlesAsync();
}
