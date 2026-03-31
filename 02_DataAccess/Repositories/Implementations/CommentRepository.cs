using _01_Entities.Core;
using _02_DataAccess.Context;
using _02_DataAccess.Repositories.Interfaces;

namespace _02_DataAccess.Repositories.Implementations;

public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{
    public CommentRepository(FirestoreContext context) : base(context, "Comments")
    {
    }
}
