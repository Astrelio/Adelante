using System.ComponentModel.DataAnnotations;
using Google.Cloud.Firestore;
using _01_Entities.Enums;


namespace _01_Entities.Core;

[FirestoreData]
public class Comment : BaseEntity
{
    [FirestoreProperty]
    [Required]
    public string ArticleId { get; set; } = string.Empty;

    [FirestoreProperty]
    [MaxLength(100)]
    public string? AuthorName { get; set; }

    [FirestoreProperty]
    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [FirestoreProperty]
    [MaxLength(45)] // Max IP length for IPv6 mapping
    public string? IpAddress { get; set; }

    [FirestoreProperty]
    public CommentStatus Status { get; set; } = CommentStatus.Pending;
}
