using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Lampose_Rider.Pages
{
    public partial class Login
    {
        LoginViewModels loginViewModels = new LoginViewModels();
        RiderViewModels RiderVm = new RiderViewModels();
        [Inject] public ILoginServices LoginServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        [Inject] public IToastService ToastService { get; set; } = default;

        [Inject] public IRiderServices RiderServices { get; set; }
        [Inject] public IJSRuntime JS { get; set; }
        private bool IsShow { get; set; } = true;
        public int USER_ID { get; set; }
        public int RiderId { get; set; }
        public bool PageShowDiakogue { get; set; }
        public bool adminacceptpopup { get; set; }
        [Parameter] public string ParaId { get; set; }
        public int Para_Id;
        protected override async Task OnInitializedAsync()
        {
            try
            {
                var token = await localStorage.GetItemAsync<string>("Lampose.Rider.partner_token");

                if (string.IsNullOrWhiteSpace(token))
                {
                    USER_ID = 0;
                    RiderId = 0;

                    PageShowDiakogue = true;
                    adminacceptpopup = false;

                    return;
                }
             

                USER_ID = JwtHelper.GetUserId(token);
                RiderId = JwtHelper.GetRiderId(token);



                if (USER_ID == 0)
                {
                    PageShowDiakogue = true;
                    adminacceptpopup = false;
                    return;
                }
                else
                {
                    if(ParaId != null)
                    {
                        Para_Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));
                    }
                  
                

                        if (RiderId != 0)
                        {
                            await Get_RiderMaster_ById(RiderId, 0);
                        }
                        else
                        {
                            await Get_RiderMaster_ById(0, USER_ID);
                        }
                    
                    if (RiderId == 0 && RiderVm.Rider_Id == 0)
                    {
                        PageShowDiakogue = false;
                        adminacceptpopup = false;

                        var PUserId = EncodeAndDecode.EncodeTo64(Convert.ToString(USER_ID));
                        var PRiderId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));

                        NavigationManager.NavigateTo($"/register/{PUserId}/{PRiderId}");
                    }
                    else
                    {
                        if (RiderVm.is_submit == 1)
                        {
                            PageShowDiakogue = true;
                            adminacceptpopup = true;

                            return;
                        }
                    }
                }

                //if (RiderId != 0)
                //{
                //    await Get_RiderMaster_ById(RiderId, 0);
                //}
                //if(RiderId == 0)
                //{
                //    await Get_RiderMaster_ById(0, USER_ID);
                //}

                //if (USER_ID <= 0)
                //{
                //    USER_ID = 0;
                //    RiderId = 0;

                //    PageShowDiakogue = true;
                //    adminacceptpopup = false;

                //    return;
                //}
                //if (RiderId != 0 &&
                //    RiderVm.is_verified == 0 &&
                //    RiderVm.is_submit == 1)
                //{
                //    PageShowDiakogue = true;
                //    adminacceptpopup = true;

                //    return;
                //}

                //if (RiderId == 0 && RiderVm.is_submit == 0)
                //{
                //    PageShowDiakogue = false;
                //    adminacceptpopup = false;

                //    var PUserId =EncodeAndDecode.EncodeTo64(Convert.ToString(USER_ID));

                //    NavigationManager.NavigateTo($"/register/{PUserId}");

                //    return;
                //}
                //if (RiderId == 0 && RiderVm.is_submit != 0 )
                //{
                //    PageShowDiakogue = false;
                //    adminacceptpopup = true;



                //    return;
                //}

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                USER_ID = 0;
                RiderId = 0;

                PageShowDiakogue = true;
                adminacceptpopup = false;
            }
        }


        //protected override async Task OnInitializedAsync()
        //{
        //    var token = await localStorage.GetItemAsync<string>("Lampose.Rider.partner_token");
        //    //USER_ID = JwtHelper.GetUserId(token);

        //    if (string.IsNullOrEmpty(token))
        //    {
        //        USER_ID = 0;
        //        PageShowDiakogue = true;

        //    }
        //    if (!string.IsNullOrEmpty(token))
        //    {

        //        try
        //        {
        //            USER_ID = JwtHelper.GetUserId(token);
        //            RiderId = JwtHelper.GetRiderId(token);
        //            await Get_RiderMaster_ById(RiderId, 0);

        //            if (USER_ID == 0)
        //            {
        //                USER_ID = 0;
        //                PageShowDiakogue = true;
        //                adminacceptpopup = false;
        //            }
        //            if (USER_ID != 0)
        //            {

        //                if (RiderId != 0 && RiderVm.is_verified == 0 && RiderVm.is_submit == 1)
        //                {
        //                    PageShowDiakogue = true;
        //                    adminacceptpopup = true;
        //                }
        //                if ( RiderId != 0 && RiderVm.is_verified != 0 && RiderVm.is_submit == 1)
        //                {
        //                    PageShowDiakogue = false;
        //                    adminacceptpopup = false;
        //                    NavigationManager.NavigateTo($"/dashboard");


        //                }
        //                if (RiderId == 0 || RiderVm.is_submit == 0)
        //                {
        //                    PageShowDiakogue = false;
        //                    adminacceptpopup = false;
        //                    var PUserId = EncodeAndDecode.EncodeTo64(Convert.ToString(USER_ID));
        //                    NavigationManager.NavigateTo($"/register/{PUserId}");
        //                }
        //            }
        //        }
        //        catch (Exception)
        //        {
        //            USER_ID = 0;
        //            PageShowDiakogue = true;
        //            adminacceptpopup = false;
        //        }
        //    }
        //}


        public async Task Get_RiderMaster_ById(int Rider_Id = 0, int UserId = 0)
        {
            var result = await RiderServices.Get_RiderMaster_ById(Rider_Id, UserId);

            if (result != null)
            {
                RiderVm = result;

            }

            StateHasChanged();
        }

        public async Task HandleSubmit()
        {

            var result = await LoginServices.SendOTPAsync(loginViewModels.PhoneNumber);

            if (result == null || result == "FAILED" || result.StartsWith("ERROR"))
            {
                IsShow = false;
                ToastService.ShowError("Failed to send OTP");
            }
            else
            {
                // Show OTP in toast message
                ToastService.ShowSuccess($"OTP sent successfully: {result}");

                var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(loginViewModels.PhoneNumber));
                NavigationManager.NavigateTo($"/otp/{ParaId}");
            }


        }
        private async Task Logout()
        {
            await localStorage.RemoveItemAsync("Lampose.Rider.partner_token");
            NavigationManager.NavigateTo("/");
            adminacceptpopup = false;
        }

    }
}
