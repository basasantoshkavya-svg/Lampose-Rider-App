using Lampose_Rider.Models;
using Newtonsoft.Json;
using System.Text;
using static Lampose_Rider.Models.LoginViewModels;

namespace Lampose_Rider.Services
{
    public class LoginServices : ILoginServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public LoginServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<string> SendOTPAsync(string PhoneNumber)
        {
            try
            {
                string url = $"{liveUrlViewModel.LiveURL}/api/Login/SendOTP/{PhoneNumber}";

                // GET request (NO BODY)
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return responseContent;
                }
                else
                {
                    return "FAILED";
                }
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }

        }

        public async Task<LoginResponseViewModel> VerifyOTPAsync(LoginViewModels model)
        {
            try
            {
                // Convert model → JSON
                var jsonData =
                    JsonConvert.SerializeObject(model);

                var content = new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

                string url =
                    $"{liveUrlViewModel.LiveURL}/api/Login/VerifyOTP";

                // Call API
                HttpResponseMessage response =
                    await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var json =
                        await response.Content.ReadAsStringAsync();

                    // Deserialize response
                    return JsonConvert.DeserializeObject<LoginResponseViewModel>(json);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("OTP Verify Failed: " + ex.Message);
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
        public async Task<IList<MFViewModels>> GET_GENDER_LIST()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/GET_GENDER_LIST";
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

        public async Task<bool> AddUpdateUser_MASTER(UserMasterViewModels UserMaster)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(UserMaster);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/AddUpdateUser_MASTER";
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


        public async Task<UserMasterViewModels> GetUser_ById(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/GetUser_ById/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<UserMasterViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }


        public async Task<IList<UserMasterViewModels>> GetUser_List(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/GetUser_List/{USER_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<UserMasterViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }


        public async Task<IList<MFViewModels>> PartnerType_MASTERList()
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/PartnerType_MASTERList";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<MFViewModels>>(Content);
                    return (IList<MFViewModels>)await Task.FromResult(info);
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

        public async Task<IList<MFViewModels>> UserType_MASTERList()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/UserType_MASTERList";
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

    }
}
