using Lampose_Rider.Models;
using Newtonsoft.Json;
using System.Net.Http.Json;
using System.Text;

namespace Lampose_Rider.Services
{
    public class OrderMasterServices : IOrderMasterServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public OrderMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> PlaceOrder(OrderMasterViewModels Order, List<ObjOrderItemsViewModels> ObjOrderItemsViewModels)
        {
            try
            {

                string[] paramList = new string[2];
                paramList[0] = JsonConvert.SerializeObject(Order);
                paramList[1] = JsonConvert.SerializeObject(ObjOrderItemsViewModels);

                string url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/PlaceOrder";
                var response = await _httpClient.PostAsJsonAsync(url, paramList);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(content);
                }

                return false;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IList<OrderMasterViewModels>> GetListOfOrderMaster(int USER_ID)
        {

            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/GetListOfOrderMaster/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<OrderMasterViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IList<OrderMasterViewModels>> GetListOf_OrderMaster_By_RestId(int RESTAURANT_ID, int id, string SEARCH_TEXT)
        {

            try
            {
                SEARCH_TEXT = string.IsNullOrWhiteSpace(SEARCH_TEXT) ? "0" : SEARCH_TEXT;
                string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/GetListOf_OrderMaster_By_RestId/{RESTAURANT_ID}/{id}/{SEARCH_TEXT}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<OrderMasterViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
        //public async Task<IList<OrderMasterViewModels>> GetListOf_OrderMaster_By_RestId(int RESTAURANT_ID, int id)
        //{

        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/GetListOf_OrderMaster_By_RestId/{RESTAURANT_ID}/{id}";
        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();
        //            return JsonConvert.DeserializeObject<IList<OrderMasterViewModels>>(Content);
        //        }
        //        return null;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public async Task<IList<OrderItemsViewModels>> GETLIST_ORDER_ITEMS(int ORDER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/GETLIST_ORDER_ITEMS/{ORDER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<OrderItemsViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatus(OrderMasterViewModels Order)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(Order);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/UpdateOrderStatus";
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

        public async Task<OrderMasterViewModels> GetOrderMaster_ById(int ORDER_ID)
        {

            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/GetOrderMaster_ById/{ORDER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<OrderMasterViewModels>(Content);
                    return (OrderMasterViewModels)await Task.FromResult(info);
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

        public async Task<OrderMasterViewModels> GET_POP_FOOD_ORDER_BYID(int RESTAURANT_ID, int ORDER_STATUS)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/GET_POP_FOOD_ORDER_BYID/{RESTAURANT_ID}/{ORDER_STATUS}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<OrderMasterViewModels>(Content);
                    return (OrderMasterViewModels)await Task.FromResult(info);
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


        //public async Task<OrderMasterViewModels> GetORDERSTATUS_COUNT(int RESTAURANT_ID, int MfId)
        //{
        //    try

        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/OrderStatus/GetORDERSTATUS_COUNT/{RESTAURANT_ID}/{MfId}";
        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();
        //            var info = JsonConvert.DeserializeObject<OrderMasterViewModels>(Content);
        //            return (OrderMasterViewModels)await Task.FromResult(info);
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
    }
}
