using Lampose_Rider.Models;
using Newtonsoft.Json;
using System.Text;

namespace Lampose_Rider.Services
{
    public class RiderServices : IRiderServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RiderServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> ADDUPDATE_RIDER_MASTER(RiderViewModels RiderVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(RiderVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/Rider/ADDUPDATE_RIDER_MASTER";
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

        public async Task<RiderViewModels> Get_RiderMaster_ById( int Rider_Id = 0, int UserId = 0)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}" + $"/api/Rider/Get_RiderMaster_ById" + $"?Rider_Id={Rider_Id}" + $"&UserId={UserId}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content =
                        await response.Content.ReadAsStringAsync();

                    var info =
                        JsonConvert .DeserializeObject<RiderViewModels>(Content);

                    return info;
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

        //public async Task<RiderViewModels> Get_RiderMaster_ById(int Rider_Id)
        //{
        //    try

        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/Rider/Get_RiderMaster_ById/{Rider_Id}";
        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();
        //            var info = JsonConvert.DeserializeObject<RiderViewModels>(Content);
        //            return (RiderViewModels)await Task.FromResult(info);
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

        public async Task<IList<RiderViewModels>> Get_RiderMaster_List()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Rider/Get_RiderMaster_List";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<RiderViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IList<MFViewModels>> GET_VEHICLE_TYPE_LIST()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/GET_VEHICLE_TYPE_LIST";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<MFViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<UserAddressViewModel> GetUserAddress_ById(int ADDRESS_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/UserAddress/GetUserAddress_ById/{ADDRESS_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<UserAddressViewModel>(Content);
                    return (UserAddressViewModel)await Task.FromResult(info);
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
