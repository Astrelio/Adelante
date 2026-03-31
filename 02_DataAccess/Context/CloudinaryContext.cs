using CloudinaryDotNet;

namespace _02_DataAccess.Context;

public class CloudinaryContext
{
    public Cloudinary Cloudinary { get; }

    public CloudinaryContext(string cloudName, string apiKey, string apiSecret)
    {
        Account account = new Account(cloudName, apiKey, apiSecret);
        Cloudinary = new Cloudinary(account);
        Cloudinary.Api.Secure = true;
    }
}
