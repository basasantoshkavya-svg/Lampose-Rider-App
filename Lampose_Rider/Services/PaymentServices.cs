using Lampose_Rider.Models;
using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using System.Text;

namespace Lampose_Rider.Services
{
    public class PaymentServices : IPaymentServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public PaymentServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<IList<PaymentViewModels>> Payments_ById(int PaymentId)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Payment/Payments_ById/{PaymentId}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<PaymentViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<PaymentViewModels> Payments_ById_RIDER(int ReferenceId, int UserId, string ReferenceType)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Payment/Payments_ById_RIDER/{ReferenceId}/{UserId}/{ReferenceType}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<PaymentViewModels>(Content);
                    return (PaymentViewModels)await Task.FromResult(info);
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

        public async Task<bool> Payments_Add(PaymentViewModels PaymentVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(PaymentVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/Payment/Payments_Add";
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
    }
}
