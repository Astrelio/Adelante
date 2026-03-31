using System.ComponentModel.DataAnnotations;
using Google.Cloud.Firestore;

namespace _01_Entities.Core;

[FirestoreData]
public class StaticSection : BaseEntity
{
    [FirestoreProperty]
    [Required]
    [MaxLength(50)]
    public string SectionKey { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    public string Content { get; set; } = string.Empty;
}
