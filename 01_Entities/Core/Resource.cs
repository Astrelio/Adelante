using System.ComponentModel.DataAnnotations;
using Google.Cloud.Firestore;
using _01_Entities.Enums;


namespace _01_Entities.Core;

[FirestoreData]
public class Resource : BaseEntity
{
    [FirestoreProperty]
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    public ResourceType Type { get; set; } = ResourceType.Pdf;

    [FirestoreProperty]
    [Required]
    public string Url { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    public string UploadedById { get; set; } = string.Empty;

    // Denormalized property for faster reads
    [FirestoreProperty]
    public string UploaderName { get; set; } = string.Empty;
}
