using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Google.Cloud.Firestore;
using _01_Entities.Enums;


namespace _01_Entities.Core;

[FirestoreData]
public class Article : BaseEntity
{
    [FirestoreProperty]
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    [MaxLength(150)]
    public string Slug { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    public string Content { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    public string AuthorId { get; set; } = string.Empty;
    
    // Denormalized property for faster reads
    [FirestoreProperty]
    public string AuthorName { get; set; } = string.Empty;

    // Denormalized property for faster reads
    [FirestoreProperty]
    public string? AuthorAvatarUrl { get; set; }

    [FirestoreProperty]
    public string? CloudinaryImageUrl { get; set; }

    [FirestoreProperty]
    public PostStatus Status { get; set; } = PostStatus.Draft;

    [FirestoreProperty]
    public List<string> Tags { get; set; } = new List<string>();
}
