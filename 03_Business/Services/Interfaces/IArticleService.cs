using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using _01_Entities.Core;
using _01_Entities.DTOs;

namespace _03_Business.Services.Interfaces;

public interface IArticleService
{
    Task<Article> CreateArticleAsync(ArticleCreateDto dto, string authorId, string authorName, Stream? imageStream, string? imageFileName);
    Task<Article?> GetArticleByIdAsync(string id);
    Task<IEnumerable<Article>> GetAllArticlesAsync();
    Task UpdateArticleAsync(string id, ArticleUpdateDto dto);
    Task DeleteArticleAsync(string id);
}
