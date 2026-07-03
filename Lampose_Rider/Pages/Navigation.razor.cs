using Blazored.LocalStorage;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Partner_app.Services;
using Partner_app.ViewModels.Food;

namespace Lampose_Rider.Pages
{
    public partial class Navigation
    {
        [Parameter] public string OrderParaId { get; set; }
        //[Parameter] public string OrderRestId { get; set; }
        //[Parameter] public string OrderUserId { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] IOrderMasterServices OrderMasterServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] IRiderServices RiderServices { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        public int OrderId { get; set; }
        //public int RestaurentId { get; set; }
        //public int UserId { get; set; }
        OrderMasterViewModels OrderMasterVm = new OrderMasterViewModels();
        RestaurantUserViewModels RestaurantViewModels = new RestaurantUserViewModels();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        UserAddressViewModel useraddressvm = new UserAddressViewModel();
        int _step = 0;
        public int RestaurantId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //var token = await localStorage.GetItemAsync<string>("Lampose.Rider.partner_token");
            //USER_ID = JwtHelper.GetUserId(token);

            OrderId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(OrderParaId));
            //RestaurentId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(OrderRestId));
            //UserId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(OrderUserId));

           
           
            await GetOrderMaster_ById(OrderId);
           
            await OrderItemList(OrderId);
            await OrderList(OrderMasterVm.RESTAURANT_ID);
            await Task.WhenAll(GetUser_ById(OrderMasterVm.USER_ID), GET_RESTAURANT_Master_BYID(OrderMasterVm.RESTAURANT_ID));

        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await GetCurrentLocation();

                StateHasChanged();
            }
        }
        //protected override async Task OnAfterRenderAsync(bool firstRender)
        //{
        //    if (firstRender)
        //    {
        //        await JS.InvokeVoidAsync(
        //            "startLiveLocationTracking",
        //            DotNetObjectReference.Create(this));
        //    }
        //}
        public async Task GET_RESTAURANT_Master_BYID(int RestaurantId)
        {

            var result = await RestaurantUserServices.Restaurant_ByID(RestaurantId);
            if (result != null)
            {
                RestaurantViewModels = result;
            }
            StateHasChanged();
        }
        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM = result;
            }

        }

        public async Task GetOrderMaster_ById(int ORDER_ID)
        {
            var result = await OrderMasterServices.GetOrderMaster_ById(ORDER_ID);
            if (result != null)
            {
                OrderMasterVm = result;
            }
            await UserAddressById(OrderMasterVm.ADDRESS_ID);

            StateHasChanged();
        }


        public async Task HandleSumbit(string ordercode, int orderstatusid, int orderid , int ID)
        {
            if (ID == 0)
            {
                if (orderstatusid == 44)
                {
                    _step = Math.Max(_step, 1);
                }
                if (orderstatusid == 16)
                {
                    _step = Math.Max(_step, 2);
                }
                if (orderstatusid == 46)
                {
                    _step = Math.Max(_step, 3);
                }
              

                if (orderstatusid == 44 || orderstatusid == 16 || orderstatusid == 46)
                {
                    OrderMasterVm.ORDER_CODE = ordercode;
                    OrderMasterVm.ORDER_STATUS = orderstatusid;
                    OrderMasterVm.ORDER_ID = orderid;
                    OrderMasterVm.CANCEL_REASON = "";
                    OrderMasterVm.CANCELLED_BY = "";
                    OrderMasterVm.ORDER_TYPE = "";
                    OrderMasterVm.SPECIAL_INSTRUCTIONS = "";
                    OrderMasterVm.UserName = "";

                    var result = await OrderMasterServices.UpdateOrderStatus(OrderMasterVm);
                    await GetOrderMaster_ById(OrderId);
                    if (orderstatusid == 44)
                    {
                        await OrderList(OrderMasterVm.RESTAURANT_ID);
                        await Task.WhenAll(GetUser_ById(OrderMasterVm.USER_ID), GET_RESTAURANT_Master_BYID(OrderMasterVm.RESTAURANT_ID));
                    }
                    StateHasChanged();
                }
            }
            if (ID == 1)
            {
                if (orderstatusid == 17)
                {
                    var OrderCode = EncodeAndDecode.EncodeTo64(Convert.ToString(ordercode));
                    var OStatusId = EncodeAndDecode.EncodeTo64(Convert.ToString(orderstatusid));
                    var Order_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(orderid));
                    var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(OrderMasterVm.RESTAURANT_ID));
                    var OUserId = EncodeAndDecode.EncodeTo64(Convert.ToString(OrderMasterVm.USER_ID));
                    Nav.NavigateTo($"/delivery-confirm/{OrderCode}/{OStatusId}/{Order_Id}/{RestId}/{OUserId}");
                }
            }
        }


        public async Task OpenNavigation()
        {
            string url = "";

            // RESTAURANT NAVIGATION
            if (OrderMasterVm.ORDER_STATUS == 41 ||
                OrderMasterVm.ORDER_STATUS == 44)
            {
                url =
                    $"https://www.google.com/maps/dir/?api=1&destination={RestaurantViewModels.Latitude},{RestaurantViewModels.Longitude}&travelmode=driving";
            }

            // CUSTOMER NAVIGATION
            if (OrderMasterVm.ORDER_STATUS == 16 ||
                OrderMasterVm.ORDER_STATUS == 46)
            {
                url =
                    $"https://www.google.com/maps/dir/?api=1&destination={OrderMasterVm.LATITUDE},{OrderMasterVm.LONGITUDE}&travelmode=driving";
            }

            await JS.InvokeVoidAsync("open", url, "_blank");
        }


        #region MAP
        public decimal CurrentLatitude { get; set; }

        public decimal CurrentLongitude { get; set; }

        //private string GetRoutePolyline(
        //    decimal startLng,
        //    decimal startLat,
        //    decimal endLng,
        //    decimal endLat)
        //{
        //    return $"{startLng},{startLat}|{endLng},{endLat}";
        //}
        public class GeoLocation
        {
            public double latitude { get; set; }

            public double longitude { get; set; }
        }

        #region DONT REMOVE  COMMENT IN THIS REGION 


        [JSInvokable]
        //    public async Task UpdateLiveLocation(
        //double latitude,
        //double longitude)
        //    {
        //        CurrentLatitude =
        //            Convert.ToDecimal(latitude);

        //        CurrentLongitude =
        //            Convert.ToDecimal(longitude);

        //        Console.WriteLine($"LIVE LAT : {CurrentLatitude}");
        //        Console.WriteLine($"LIVE LNG : {CurrentLongitude}");

        //        StateHasChanged();

        //        await Task.CompletedTask;
        //    }

        private async Task GetCurrentLocation()
        {
            try
            {
                var position =
                    await JS.InvokeAsync<GeoLocation>(
                        "getCurrentLocation");

                CurrentLatitude =
                    Convert.ToDecimal(position.latitude);

                CurrentLongitude =
                    Convert.ToDecimal(position.longitude);

                Console.WriteLine($"LAT : {CurrentLatitude}");
                Console.WriteLine($"LNG : {CurrentLongitude}");

                StateHasChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        #endregion
        //private async Task GetCurrentLocation()
        //{
        //    try
        //    {
        //        var position =
        //            await JS.InvokeAsync<GeoLocation>(
        //                "getCurrentLocation");

        //        CurrentLatitude =
        //            Convert.ToDecimal(position.latitude);

        //        CurrentLongitude =
        //            Convert.ToDecimal(position.longitude);
        //        Console.WriteLine($"LAT : {CurrentLatitude}");
        //        Console.WriteLine($"LNG : {CurrentLongitude}");
        //        StateHasChanged();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}




        //        private string BuildMapUrl(
        //          decimal startLat,
        //          decimal startLng,
        //          decimal endLat,
        //          decimal endLng,
        //          string endIcon,
        //          string endColor)
        //        {
        //            return
        //                $"https://maps.geoapify.com/v1/staticmap?" +
        //                $"style=osm-bright-smooth" +
        //                $"&width=900" +
        //                $"&height=500" +
        //                $"&zoom=13" +

        //                $"&marker=lonlat:{startLng},{startLat};type:material;color:%231e293b;icontype:awesome;text:R" +

        //                $"&marker=lonlat:{endLng},{endLat};type:material;color:{endColor};icontype:awesome;text:D" +

        //               $"&path=fill:none|stroke:%2316a34a|stroke-width:5|lineDash:8,8|" +
        //$"{startLng},{startLat}|" +
        //$"{endLng},{endLat}" +
        //                $"&apiKey=38d9592c33e24b4b97ec5c76adba90f9";
        //        }


        private string BuildMapUrl(
    decimal startLat,
    decimal startLng,
    decimal endLat,
    decimal endLng,
    string endIcon,
    string endColor)
        {
            return
                "https://maps.geoapify.com/v1/staticmap?" +

                "style=osm-bright-smooth" +
                "&width=900" +
                "&height=500" +

                // AUTO FIT BOTH LOCATIONS
                $"&area=rect:{startLng},{startLat},{endLng},{endLat}" +

                // RIDER
                $"&marker=lonlat:{startLng},{startLat};color:%231e293b;size:large;text:R" +

                // DESTINATION
                $"&marker=lonlat:{endLng},{endLat};color:{endColor};size:large;text:D" +

                // ROUTE LINE
                $"&path=stroke:%2316a34a|width:5|" +
                $"{startLng},{startLat}|" +
                $"{endLng},{endLat}" +

                "&apiKey=38d9592c33e24b4b97ec5c76adba90f9";
        }

        //    private string BuildMapUrl(
        //decimal startLat,
        //decimal startLng,
        //decimal endLat,
        //decimal endLng,
        //string endIcon,
        //string endColor)
        //    {
        //        return
        //            "https://maps.geoapify.com/v1/staticmap?" +
        //            "style=osm-bright-smooth" +
        //            "&width=900" +
        //            "&height=500" +
        //            "&zoom=14" +

        //            // RIDER MARKER
        //            $"&marker=lonlat:{startLng},{startLat};color:%231e293b;size:large;text:R" +

        //            // DESTINATION MARKER
        //            $"&marker=lonlat:{endLng},{endLat};color:{endColor};size:large;text:D" +

        //            // NORMAL LINE
        //            $"&path=stroke:%2316a34a|width:4|" +
        //            $"{startLng},{startLat}|" +
        //            $"{endLng},{endLat}" +

        //            "&apiKey=38d9592c33e24b4b97ec5c76adba90f9";
        //    }
        public string RestaurantMapUrl =>
    $"https://www.google.com/maps/embed/v1/directions" +
    $"?key=AIzaSyBObtqF_9p-InzTEGXA-r98gbOU5CU65Cc" +
    $"&origin={CurrentLatitude},{CurrentLongitude}" +
    $"&destination={RestaurantViewModels.Latitude},{RestaurantViewModels.Longitude}" +
    $"&mode=driving";

        public string CustomerMapUrl =>
    $"https://www.google.com/maps/embed/v1/directions" +
    $"?key=AIzaSyBObtqF_9p-InzTEGXA-r98gbOU5CU65Cc" +
    $"&origin={CurrentLatitude},{CurrentLongitude}" +
    $"&destination={useraddressvm.LATITUDE},{useraddressvm.LONGITUDE}" +
    $"&mode=driving";

        #endregion

        #region OREDR ITEMS

        public List<OrderItemsViewModels> OrderItmLst = new List<OrderItemsViewModels>();
        public List<OrderMasterViewModels> GridData = new List<OrderMasterViewModels>();


        public async Task OrderItemList(int ORDER_ID)
        {
            var result = await OrderMasterServices.GETLIST_ORDER_ITEMS(ORDER_ID);

            if (result != null)
            {
                OrderItmLst = result.ToList();
            }
        }
        //public async Task OrderList(int RESTAURANT_ID)
        //{

        //    GridData = new List<OrderMasterViewModels>();
        //    var result = await OrderMasterServices.GetListOf_OrderMaster_By_RestId(RESTAURANT_ID, 44);
        //    if (result != null)
        //    {
        //        GridData = result.ToList();
        //        StateHasChanged();
        //    }
        //}
        public async Task OrderList(int RESTAURANT_ID)
        {
            var result = await OrderMasterServices
                .GetListOf_OrderMaster_By_RestId(RESTAURANT_ID, 44,null);

            if (result != null)
            {
                GridData = result
                    .Where(x => x.ORDER_ID == OrderId)
                    .ToList();

                StateHasChanged();
            }
        }
        #endregion

        public async Task UserAddressById(int ADDRESS_ID)
        {

            var result = await RiderServices.GetUserAddress_ById(ADDRESS_ID);
            if (result != null)
            {
                useraddressvm = result;
            }


            StateHasChanged();
        }
        public async Task CallCustomer()
        {
            if (!string.IsNullOrWhiteSpace(UserVM.PhoneNumber))
            {
                await JS.InvokeVoidAsync(
                    "open",
                    $"tel:{UserVM.PhoneNumber}",
                    "_self");
            }
        }
    }
}
