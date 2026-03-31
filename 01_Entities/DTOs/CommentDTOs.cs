using System.ComponentModel.DataAnnotations;

namespace _01_Entities.DTOs;

public class CommentCreateDto
{
    [Required]
    public string ArticleId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? AuthorName { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;
}
