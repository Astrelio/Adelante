using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AutoMapper;
using _01_Entities.Core;
using _01_Entities.DTOs;
using _02_DataAccess.Repositories.Interfaces;
using _02_DataAccess.Services.Interfaces;
using _03_Business.Services.Interfaces;

namespace _03_Business.Services.Implementations;

public class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepository;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IMapper _mapper;

    public ArticleService(IArticleRepository articleRepository, ICloudinaryService cloudinaryService, IMapper mapper)
    {
        _articleRepository = articleRepository;
        _cloudinaryService = cloudinaryService;
        _mapper = mapper;
    }

    public async Task<Article> CreateArticleAsync(ArticleCreateDto dto, string authorId, string authorName, Stream? imageStream, string? imageFileName)
    {
        var article = _mapper.Map<Article>(dto);
        article.AuthorId = authorId;
        article.AuthorName = authorName;

        // Upload image if provided
        if (imageStream != null && !string.IsNullOrEmpty(imageFileName))
        {
            article.CloudinaryImageUrl = await _cloudinaryService.UploadImageAsync(imageStream, imageFileName);
        }

        return await _articleRepository.AddAsync(article);
    }

    public async Task<Article?> GetArticleByIdAsync(string id)
    {
        return await _articleRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Article>> GetAllArticlesAsync()
    {
        return await _articleRepository.GetAllAsync();
    }

    public async Task UpdateArticleAsync(string id, ArticleUpdateDto dto)
    {
        var existingArticle = await _articleRepository.GetByIdAsync(id);
        if (existingArticle != null)
        {
            _mapper.Map(dto, existingArticle);
            await _articleRepository.UpdateAsync(existingArticle);
        }
    }

    public async Task DeleteArticleAsync(string id)
    {
        // Should also potentially delete from cloudinary, skipped for simplicity now
        await _articleRepository.DeleteAsync(id);
    }
}
