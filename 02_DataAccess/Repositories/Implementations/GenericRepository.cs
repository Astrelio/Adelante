using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Google.Cloud.Firestore;
using _01_Entities.Core;
using _02_DataAccess.Context;
using _02_DataAccess.Repositories.Interfaces;

namespace _02_DataAccess.Repositories.Implementations;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly FirestoreDb _firestoreDb;
    protected readonly CollectionReference _collection;

    public GenericRepository(FirestoreContext context, string collectionName)
    {
        _firestoreDb = context.Db;
        _collection = _firestoreDb.Collection(collectionName);
    }

    public async Task<T?> GetByIdAsync(string id)
    {
        var document = _collection.Document(id);
        var snapshot = await document.GetSnapshotAsync();
        
        if (snapshot.Exists)
        {
            var entity = snapshot.ConvertTo<T>();
            entity.Id = snapshot.Id;
            return entity;
        }

        return null;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        List<T> entities = new List<T>();
        var querySnapshot = await _collection.GetSnapshotAsync();

        foreach (var documentSnapshot in querySnapshot.Documents)
        {
            if (documentSnapshot.Exists)
            {
                var entity = documentSnapshot.ConvertTo<T>();
                entity.Id = documentSnapshot.Id;
                entities.Add(entity);
            }
        }
        return entities;
    }

    public async Task<T> AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        
        var documentReference = await _collection.AddAsync(entity);
        entity.Id = documentReference.Id;
        
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        var document = _collection.Document(entity.Id);
        await document.SetAsync(entity, SetOptions.Overwrite);
    }

    public async Task DeleteAsync(string id)
    {
        var document = _collection.Document(id);
        await document.DeleteAsync();
    }
}
