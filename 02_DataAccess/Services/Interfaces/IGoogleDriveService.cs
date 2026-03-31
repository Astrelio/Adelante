using System.IO;
using System.Threading.Tasks;

namespace _02_DataAccess.Services.Interfaces;

public interface IGoogleDriveService
{
    // Stubs for Google Drive integration
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string mimeType);
    Task<bool> DeleteFileAsync(string fileId);
}
