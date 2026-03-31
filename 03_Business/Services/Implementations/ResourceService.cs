using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using _01_Entities.Core;
using _02_DataAccess.Repositories.Interfaces;
using _02_DataAccess.Services.Interfaces;
using _03_Business.Services.Interfaces;

namespace _03_Business.Services.Implementations;

public class ResourceService : IResourceService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IGoogleDriveService _googleDriveService;

    public ResourceService(IResourceRepository resourceRepository, ICloudinaryService cloudinaryService, IGoogleDriveService googleDriveService)
    {
        _resourceRepository = resourceRepository;
        _cloudinaryService = cloudinaryService;
        _googleDriveService = googleDriveService;
    }

    public async Task<Resource> CreateResourceAsync(Resource resource, Stream? fileStream, string? fileName)
    {
        // Depending on type, use correct service
        if (fileStream != null && !string.IsNullOrEmpty(fileName))
        {
            if (resource.Type == _01_Entities.Enums.ResourceType.CloudinaryImage)
            {
                resource.Url = await _cloudinaryService.UploadImageAsync(fileStream, fileName);
            }
            // else if resource.Type == ResourceType.Pdf / DriveLink ... 
            // _googleDriveService invocation logic
        }

        return await _resourceRepository.AddAsync(resource);
    }

    public async Task<IEnumerable<Resource>> GetAllResourcesAsync()
    {
        return await _resourceRepository.GetAllAsync();
    }

    public async Task DeleteResourceAsync(string id)
    {
        await _resourceRepository.DeleteAsync(id);
    }
}
