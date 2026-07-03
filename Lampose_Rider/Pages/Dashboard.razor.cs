using Blazored.LocalStorage;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Lampose_Rider.Services;
namespace Lampose_Rider.Pages
{
    public partial class Dashboard
    {
        RiderResponseViewModels RiderLoginVm = new RiderResponseViewModels();
        RiderResponseViewModels RiderVm = new RiderResponseViewModels();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] NavigationManager NavigationManager { get; set; }
        [Inject] IRiderResponseServices RiderResponseServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        [Inject]  FirebaseRealtimeService FirebaseRealtimeService { get; set; }
        public int RiderId;
        public int UserId;
        private bool IsOnline = false;
        private PeriodicTimer? _trackingTimer;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Rider.partner_token");
            RiderId = JwtHelper.GetRiderId(token);
            UserId = JwtHelper.GetUserId(token);
            await Task.WhenAll( RiderLoginById(RiderId), GetUser_ById(UserId) , Rider_Order_Assign_ById(RiderId));
        }

        public async Task Rider_Order_Assign_ById(int RiderId)
        {

            var result = await RiderResponseServices.Rider_Order_Assign_ById( RiderId);
            if (result != null)
            {
                RiderVm = result;
            }
        }
        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM = result;
            }

        }
        //public async Task RiderLoginSave()
        //{
        //    try
        //    {
        //        RiderLoginVm.Online_Offline_Status =
        //    RiderLoginVm.Online_Offline_Status == 1 ? 0 : 1;

        //        var Rider = new RiderResponseViewModels
        //        {
        //            PrimaryKeyId = RiderLoginVm.PrimaryKeyId,
        //            RiderId = RiderId,
        //            Online_Offline_Status = RiderLoginVm.Online_Offline_Status,

        //            Latitude = RiderLoginVm.Latitude,
        //            Longitude = RiderLoginVm.Longitude,
        //            Rider_Available_Status = 0,
        //            UserId = UserId,
        //        };

        //        await RiderResponseServices.AddRiderLogin(Rider);
        //        await RiderLoginById(RiderId);
        //        StateHasChanged();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}
        public class GeoLocation
        {
            public double latitude { get; set; }

            public double longitude { get; set; }
        }
        public async Task RiderLoginSave()
        {
            try
            {
                var position =   await JS.InvokeAsync<GeoLocation>(  "getCurrentLocation");

                RiderLoginVm.Latitude =      Convert.ToSingle(position.latitude);

                RiderLoginVm.Longitude =   Convert.ToSingle(position.longitude);

                RiderLoginVm.Online_Offline_Status =   RiderLoginVm.Online_Offline_Status == 1 ? 0 : 1;

                var Rider =
                    new RiderResponseViewModels
                    {
                        PrimaryKeyId = RiderLoginVm.PrimaryKeyId,
                        RiderId = RiderId,
                        Online_Offline_Status = RiderLoginVm.Online_Offline_Status,
                        Latitude =  RiderLoginVm.Latitude,
                        Longitude = RiderLoginVm.Longitude,
                        Rider_Available_Status =  0,
                        UserId = UserId
                    };

                Console.WriteLine(
                    "CURRENT LAT : " + Rider.Latitude);

                Console.WriteLine(
                    "CURRENT LONG : " + Rider.Longitude);

                await RiderResponseServices.AddRiderLogin(Rider);

                await Rider_Order_Assign_ById(RiderId);
                if (RiderLoginVm.Online_Offline_Status == 1)
                {
                    StartTracking();
                }
                RiderEvents.NotifyStatusChanged();
                await RiderLoginById(RiderId);

                StateHasChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public async void StartTracking()
        {
            _trackingTimer =
                new PeriodicTimer(
                    TimeSpan.FromSeconds(5));

            while (
                await _trackingTimer.WaitForNextTickAsync())
            {
                try
                {
                    // GET CURRENT GPS
                    var position =
                        await JS.InvokeAsync<GeoLocation>(
                            "getCurrentLocation");

                    Console.WriteLine(
                        "LIVE LAT : " + position.latitude);

                    Console.WriteLine(
                        "LIVE LNG : " + position.longitude);

                    // SEND TO FIREBASE
                    await FirebaseRealtimeService.UpdateRiderLocation(
                            new FirebaseRiderTracking
                            {
                                RiderId = RiderId,

                                OrderId = RiderVm.OrderId,

                                Latitude = position.latitude,

                                Longitude = position.longitude,

                                UpdatedAt = DateTime.UtcNow
                            });
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        public async Task RiderLoginById(int Rider_Id)
        {

            var result = await RiderResponseServices.GetRiderLoginByRiderId(RiderId);
            if (result != null)
            {
                RiderLoginVm = result;
            }

        }

        #region Location

        public decimal CurrentLatitude;
        public decimal CurrentLongitude;
        [JSInvokable]
        public Task ReceiveLocation(
            double latitude,
            double longitude,
            string address,
            string landmark,
            string area,
            string city,
            string pincode)
        {
            RiderLoginVm.Latitude =
                Convert.ToSingle(latitude);

            RiderLoginVm.Longitude =
                Convert.ToSingle(longitude);

            Console.WriteLine(
                "RECEIVED LAT : " + RiderLoginVm.Latitude);

            Console.WriteLine(
                "RECEIVED LONG : " + RiderLoginVm.Longitude);

            StateHasChanged();

            return Task.CompletedTask;
        }

        #endregion



        public async Task OpenNavigationPage()
        {
            var OrderParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(RiderVm.OrderId));
            NavigationManager.NavigateTo($"/navigate{OrderParaId}");
        }
    }
}
