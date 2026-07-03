using Lampose_Rider.Models;
using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using System.Data;
using System.Net.Http.Json;
using System.Text;

namespace Partner_app.Services
{
    public class RestaurantUserServices : IRestaurantUserServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RestaurantUserServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
      

        public async Task<RestaurantUserViewModels> Restaurant_ByID(int RESTAURANT_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/Restaurant_ByID/{RESTAURANT_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<RestaurantUserViewModels>(Content);
                    return (RestaurantUserViewModels)await Task.FromResult(info);
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                throw;
            }
        }

    
    }
}

