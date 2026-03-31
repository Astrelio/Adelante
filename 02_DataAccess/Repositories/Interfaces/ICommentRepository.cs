using _01_Entities.Core;

namespace _02_DataAccess.Repositories.Interfaces;

public interface ICommentRepository : IGenericRepository<Comment>
{
    // e.g., Task<IEnumerable<Comment>> GetCommentsByArticleIdAsync(string articleId);
}
