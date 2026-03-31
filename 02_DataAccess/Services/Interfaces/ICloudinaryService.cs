using System.IO;
using System.Threading.Tasks;

namespace _02_DataAccess.Services.Interfaces;

public interface ICloudinaryService
{
    Task<string> UploadImageAsync(Stream fileStream, string fileName);
    Task<bool> DeleteImageAsync(string publicId);
}
