using Microsoft.AspNetCore.Components.Forms;

namespace Lampose_Rider.Services
{
    public interface IFirebaseStorageService
    {
        //Task<string> UploadImageAsync(IBrowserFile file);

        Task<string> UploadImageAsync(byte[] fileBytes,string fileName,string contentType);
        Task<bool> DeleteImageAsync(string imageUrl);
    }
}
