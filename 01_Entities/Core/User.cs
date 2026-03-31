using System.ComponentModel.DataAnnotations;
using Google.Cloud.Firestore;
using _01_Entities.Enums;


namespace _01_Entities.Core;

[FirestoreData]
public class User : BaseEntity
{
    [FirestoreProperty]
    [Required]
    public string FirebaseUid { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [FirestoreProperty]
    [Required]
    public UserRole Role { get; set; } = UserRole.Reader;

    [FirestoreProperty]
    public bool IsActive { get; set; } = true;
}
