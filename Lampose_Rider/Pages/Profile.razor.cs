using Blazored.LocalStorage;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;

namespace Lampose_Rider.Pages
{
    public partial class Profile
    {
        UserMasterViewModels userMasterViewModels = new UserMasterViewModels();

        RiderViewModels riderviewmodels = new RiderViewModels();
        RiderResponseViewModels RiderLoginVm = new RiderResponseViewModels();
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] IRiderServices RiderServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        [Inject] IRiderResponseServices RiderResponseServices { get; set; }
        public int USER_ID ;
        public int RiderId ;
        protected override async Task OnInitializedAsync()
        {

            var token = await localStorage.GetItemAsync<string>("Lampose.Rider.partner_token");
            RiderId = JwtHelper.GetRiderId(token);
            USER_ID = JwtHelper.GetUserId(token);
            await GetUser_ById(USER_ID);
            await Get_RiderMaster_ById(RiderId);
            await RiderLoginById(RiderId);
        }
        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                userMasterViewModels = result;
            }

        }
        public async Task Get_RiderMaster_ById( int Rider_Id = 0,int UserId = 0)
        {
            var result =
                await RiderServices .Get_RiderMaster_ById( Rider_Id, UserId);

            if (result != null)
            {
                riderviewmodels = result;
            }

            StateHasChanged();
        }

        private async Task Logout()
        {
            await localStorage.RemoveItemAsync("Lampose.Rider.partner_token");
            await RiderLoginSave();
            NavigationManager.NavigateTo("/");
        }

        public async Task RiderLoginSave()
        {
            try
            {
               
                var Rider =
                    new RiderResponseViewModels
                    {
                        PrimaryKeyId = RiderLoginVm.PrimaryKeyId,
                        RiderId = RiderId,
                        Online_Offline_Status = 0,
                        Latitude = RiderLoginVm.Latitude,
                        Longitude = RiderLoginVm.Longitude,
                        Rider_Available_Status = 0,
                        UserId = USER_ID
                    };

             

                await RiderResponseServices.AddRiderLogin(Rider);
                StateHasChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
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
    }
}
