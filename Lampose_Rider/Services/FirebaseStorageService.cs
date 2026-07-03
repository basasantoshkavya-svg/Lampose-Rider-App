using Lampose_Rider.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;

namespace Lampose_Rider.Services
{
    public class FirebaseStorageService : IFirebaseStorageService
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public FirebaseStorageService(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        //public async Task<string> UploadImageAsync(IBrowserFile file)
        //{
        //    try
        //    {
        //        var content = new MultipartFormDataContent();

        //        var stream = file.OpenReadStream(5 * 1024 * 1024); // 5MB
        //        var fileContent = new StreamContent(stream);
        //        fileContent.Headers.ContentType =
        //            new MediaTypeHeaderValue(file.ContentType);

        //        content.Add(fileContent, "file", file.Name);

        //        string Url = $"{liveUrlViewModel.LiveURL}/api/FirebaseStorage/upload-image";

        //        HttpResponseMessage response =
        //            await _httpClient.PostAsync(Url, content);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            return await response.Content.ReadAsStringAsync();
        //        }

        //        return null;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public async Task<string> UploadImageAsync(
    byte[] fileBytes,
    string fileName,
    string contentType)
        {
            try
            {
                var content =
                    new MultipartFormDataContent();

                var fileContent =
                    new ByteArrayContent(fileBytes);

                fileContent.Headers.ContentType =
                    new MediaTypeHeaderValue(contentType);

                content.Add(
                    fileContent,
                    "file",
                    fileName);

                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/FirebaseStorage/upload-image";

                HttpResponseMessage response =
                    await _httpClient.PostAsync(
                        Url,
                        content);

                if (response.IsSuccessStatusCode)
                {
                    return await response
                        .Content
                        .ReadAsStringAsync();
                }

                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<bool> DeleteImageAsync(
    string imageUrl)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/FirebaseStorage/delete-image?imageUrl={Uri.EscapeDataString(imageUrl)}";

                var response =
                    await _httpClient.DeleteAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var result =
                        await response.Content
                            .ReadAsStringAsync();

                    return Convert.ToBoolean(result);
                }

                return false;
            }
            catch
            {
                throw;
            }
        }

    }
}
