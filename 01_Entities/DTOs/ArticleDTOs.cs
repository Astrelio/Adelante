using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _01_Entities.DTOs;

public class ArticleCreateDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new List<string>();
}

public class ArticleUpdateDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new List<string>();
    
    // Status can be updated via this DTO
    public Enums.PostStatus Status { get; set; }
}
