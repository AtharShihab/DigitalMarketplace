using Microsoft.AspNetCore.Http;

namespace DigitalMarketplace.Services
{
    public interface IFileService
    {
        // upload
        Task<string> UploadFileAsync(IFormFile file);

        // delete
        Task DeleteFileAsync(string filePath);
    }
}