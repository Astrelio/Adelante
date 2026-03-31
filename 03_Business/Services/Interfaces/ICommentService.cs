using System.Collections.Generic;
using System.Threading.Tasks;
using _01_Entities.Core;
using _01_Entities.DTOs;

namespace _03_Business.Services.Interfaces;

public interface ICommentService
{
    Task<Comment> AddCommentAsync(CommentCreateDto dto, string? userIpAddress);
    Task<IEnumerable<Comment>> GetCommentsByArticleAsync(string articleId);
    Task ApproveCommentAsync(string commentId);
    Task RejectCommentAsync(string commentId);
    Task DeleteCommentAsync(string commentId);
}
