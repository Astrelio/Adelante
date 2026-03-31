using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using _01_Entities.Core;

namespace _03_Business.Services.Interfaces;

public interface IResourceService
{
    Task<Resource> CreateResourceAsync(Resource resource, Stream? fileStream, string? fileName);
    Task<IEnumerable<Resource>> GetAllResourcesAsync();
    Task DeleteResourceAsync(string id);
}
