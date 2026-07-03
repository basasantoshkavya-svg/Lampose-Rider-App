
using Lampose_Rider.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace Lampose_Rider.Services
{
    public class RiderResponseServices : IRiderResponseServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RiderResponseServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<int> AssignNearByRider(int OrderId, int RestaurantId, float Latitude, float Longitude)
        {
            string Url = $"{liveUrlViewModel.LiveURL}/api/RiderResponse/AssignNearByRider/{OrderId}/{RestaurantId}/{Latitude}/{Longitude}";

            var result = await _httpClient.PostAsync(Url, null);

            result.EnsureSuccessStatusCode();

            return await result.Content.ReadFromJsonAsync<int>();
        }

        public Task<bool> RiderLocation(int RiderId, float Latitude, float Longitude)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RiderOrderStatus(int OrderId, int RiderId, string Type)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddRiderLogin(RiderResponseViewModels RiderLoginVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(RiderLoginVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/RiderResponse/AddRiderLogin";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.PostAsync(Url, content);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();

                    return await Task.FromResult(Convert.ToBoolean(Content));
                }
                else
                {
                    return false;
                }
            }

            catch
            {
                throw;
            }
        }

        public async Task<RiderResponseViewModels> GetRiderLoginByRiderId(int Rider_Id)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RiderResponse/GetRiderLoginByRiderId/{Rider_Id}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<RiderResponseViewModels>(Content);
                    return (RiderResponseViewModels)await Task.FromResult(info);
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

        public async Task<List<RiderResponseViewModels>> AssignNearByRiderList(int OrderId, int RestaurantId, float Latitude, float Longitude)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/RiderResponse/AssignNearByRiderList/{OrderId}/{RestaurantId}/{Latitude}/{Longitude}";

                HttpResponseMessage response =
                    await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var result =
                        await response.Content
                        .ReadFromJsonAsync<List<RiderResponseViewModels>>();

                    return result;
                }

                return new List<RiderResponseViewModels>();
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> RiderOrderStatus( int OrderId, int RiderId,int UserId, string Type)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/RiderResponse/RiderOrderStatus/{OrderId}/{RiderId}/{UserId}/{Type}";

                HttpResponseMessage response =
                    await _httpClient.PostAsync(Url, null);

                if (response.IsSuccessStatusCode)
                {
                    var result =
                        await response.Content.ReadAsStringAsync();

                    return Convert.ToBoolean(result);
                }

                return false;
            }
            catch
            {
                throw;
            }
        }

        //public async Task<RiderResponseViewModels> Rider_Order_Assign_ById(int RiderId)
        //{
        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/RiderResponse/Rider_Order_Assign_ById/{RiderId}";

        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content =
        //                await response.Content.ReadAsStringAsync();

        //            var info =
        //                JsonConvert.DeserializeObject<RiderResponseViewModels>(Content);

        //            return info;
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}
        public async Task<RiderResponseViewModels> Rider_Order_Assign_ById(int RiderId)
        {

            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RiderResponse/Rider_Order_Assign_ById/{RiderId}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<RiderResponseViewModels>(Content);
                    return (RiderResponseViewModels)await Task.FromResult(info);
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
