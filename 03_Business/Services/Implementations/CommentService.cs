using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Options;
using _01_Entities.Core;
using _01_Entities.DTOs;
using _01_Entities.Enums;
using _01_Entities.Settings;
using _02_DataAccess.Repositories.Interfaces;
using _03_Business.Services.Interfaces;

namespace _03_Business.Services.Implementations;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IMapper _mapper;
    private readonly ModerationSettings _moderationSettings;

    public CommentService(ICommentRepository commentRepository, IMapper mapper, IOptions<ModerationSettings> options)
    {
        _commentRepository = commentRepository;
        _mapper = mapper;
        _moderationSettings = options.Value;
    }

    public async Task<Comment> AddCommentAsync(CommentCreateDto dto, string? userIpAddress)
    {
        var comment = _mapper.Map<Comment>(dto);
        comment.IpAddress = userIpAddress;

        // Profanity Check
        bool containsProfanity = ContainsProfanity(comment.Content);

        if (containsProfanity)
        {
            comment.Status = CommentStatus.Rejected;
        }
        else
        {
            // If clean, automatically approve as requested
            comment.Status = CommentStatus.Approved;
        }

        return await _commentRepository.AddAsync(comment);
    }

    private bool ContainsProfanity(string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return false;

        var contentLower = content.ToLowerInvariant();
        return _moderationSettings.BannedWords.Any(word => contentLower.Contains(word.ToLowerInvariant()));
    }

    public async Task<IEnumerable<Comment>> GetCommentsByArticleAsync(string articleId)
    {
        // For now, this gets all comments. Later we can filter by Status in the generic repo or logic
        var allComments = await _commentRepository.GetAllAsync();
        return allComments.Where(c => c.ArticleId == articleId);
    }

    public async Task ApproveCommentAsync(string commentId)
    {
        var comment = await _commentRepository.GetByIdAsync(commentId);
        if (comment != null)
        {
            comment.Status = CommentStatus.Approved;
            await _commentRepository.UpdateAsync(comment);
        }
    }

    public async Task RejectCommentAsync(string commentId)
    {
        var comment = await _commentRepository.GetByIdAsync(commentId);
        if (comment != null)
        {
            comment.Status = CommentStatus.Rejected;
            await _commentRepository.UpdateAsync(comment);
        }
    }

    public async Task DeleteCommentAsync(string commentId)
    {
        await _commentRepository.DeleteAsync(commentId);
    }
}
