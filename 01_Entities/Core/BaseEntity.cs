using System;
using Google.Cloud.Firestore;

namespace _01_Entities.Core;

// Using [FirestoreData] to mark it for the Google.Cloud.Firestore SDK
[FirestoreData]
public abstract class BaseEntity
{
    // In Firestore we typically want the document ID. 
    // Usually handled by context, but we can store it.
    [FirestoreDocumentId]
    public string Id { get; set; } = string.Empty;

    [FirestoreProperty]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [FirestoreProperty]
    public DateTime? UpdatedAt { get; set; }
}
