using System;
using System.IO;
using System.Threading.Tasks;
using _02_DataAccess.Services.Interfaces;

namespace _02_DataAccess.Services.Implementations;

public class GoogleDriveService : IGoogleDriveService
{
    // The implementation for Google Drive will require the Google.Apis.Drive.v3 package.
    // We will place stubs here until that is set up if needed.

    public GoogleDriveService()
    {
    }

    public Task<string> UploadFileAsync(Stream fileStream, string fileName, string mimeType)
    {
        throw new NotImplementedException("Google Drive Upload not yet implemented.");
    }

    public Task<bool> DeleteFileAsync(string fileId)
    {
        throw new NotImplementedException("Google Drive Delete not yet implemented.");
    }
}
