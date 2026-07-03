using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;

namespace Lampose_Rider.Pages
{
    public partial class OtpVerify
    {
        #region PROPERTIES
        [Inject] public ILoginServices LoginServices { get; set; } = default!;
        [Inject] IToastService ToastService { get; set; } = default!;
        [Inject] ILocalStorageService localStorage { get; set; }
        LoginViewModels loginViewModels = new LoginViewModels();
        string message = "";
        [Parameter] public string ParaId { get; set; }
        public string PhNo { get; set; }
        [Inject] NavigationManager NavigationManager { get; set; } = default!;

        string otp1 = "", otp2 = "", otp3 = "", otp4 = "", otp5 = "", otp6 = "";

        public bool OtpSuccessPopUp { get; set; }
        RiderViewModels RiderVm = new RiderViewModels();
        [Inject] public IRiderServices RiderServices { get; set; }
        #endregion


        protected override async Task OnInitializedAsync()
        {
            if (!String.IsNullOrEmpty(ParaId))
            {
                PhNo = EncodeAndDecode.DecodeFrom64(ParaId);
                loginViewModels.PhoneNumber = PhNo;
            }


            await GetUserTypeList();

        }

        public async Task GetUserTypeList()
        {
            var result = await LoginServices.PartnerType_MASTERList();
            if (result != null && result.Any())
            {
                loginViewModels.User_Type_Id = result.First().MfId;
            }

        }


        private async Task VerifyOTP()
        {
            loginViewModels.OTP =
                $"{otp1}{otp2}{otp3}{otp4}{otp5}{otp6}";

            if (string.IsNullOrWhiteSpace(loginViewModels.OTP))
            {
                ToastService.ShowError("Please enter OTP");
                return;
            }

            if (loginViewModels.OTP.Length != 6)
            {
                ToastService.ShowError(
                    "Please enter complete 6-digit OTP");
                return;
            }

            try
            {
                var result =
                    await LoginServices
                        .VerifyOTPAsync(loginViewModels);

                if (result != null &&
                    !string.IsNullOrEmpty(result.Token))
                {
                    await localStorage.SetItemAsync("Lampose.Rider.partner_token", result.Token);
                    await Get_RiderMaster_ById(result.riderid, 0);
                    int UserId = result.UserId;
                    if (RiderVm.Rider_Id != 0 && RiderVm.is_verified != 0)
                    {
                        NavigationManager.NavigateTo("/dashboard");
                    }
                    if(RiderVm.Rider_Id == 0 )
                    {
                        var PUserId = EncodeAndDecode.EncodeTo64(Convert.ToString(UserId));
                        var PRiderId = EncodeAndDecode.EncodeTo64(Convert.ToString(RiderVm.Rider_Id));

                        NavigationManager.NavigateTo($"/register/{PUserId}/{PRiderId}");
                    }
                    if(RiderVm.Rider_Id != 0 && RiderVm.is_verified == 0 &&  RiderVm.is_submit == 1)
                    {
                        NavigationManager.NavigateTo("/");
                    }
                    if(RiderVm.Rider_Id != 0 && RiderVm.is_verified == 0 &&  RiderVm.is_submit == 0)
                    {
                        var PUserId = EncodeAndDecode.EncodeTo64(Convert.ToString(UserId));
                        var PRiderId = EncodeAndDecode.EncodeTo64(Convert.ToString(RiderVm.Rider_Id));

                        NavigationManager.NavigateTo($"/register/{PUserId}/{PRiderId}");
                    }


                    

                 
                }
                else
                {
                    ToastService.ShowError(
                        "Invalid OTP. Please try again.");

                    OtpSuccessPopUp = false;
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                ToastService.ShowError(
                    $"Error verifying OTP: {ex.Message}");
            }
        }
      
        public async Task Get_RiderMaster_ById(int Rider_Id = 0, int UserId = 0)
        {
            var result = await RiderServices.Get_RiderMaster_ById(Rider_Id, UserId);

            if (result != null)
            {
                RiderVm = result;

            }

            StateHasChanged();
        }
        public void GoTo()
        {
            NavigationManager.NavigateTo($"/SelectServices");
        }

        ElementReference otpBox1;
        ElementReference otpBox2;
        ElementReference otpBox3;
        ElementReference otpBox4;
        ElementReference otpBox5;
        ElementReference otpBox6;



        private async Task Input(ChangeEventArgs e, int pos)
        {
            string val = e.Value?.ToString() ?? "";

            if (val.Length == 1)
            {
                if (pos == 1) await otpBox2.FocusAsync();
                if (pos == 2) await otpBox3.FocusAsync();
                if (pos == 3) await otpBox4.FocusAsync();
                if (pos == 4) await otpBox5.FocusAsync();
                if (pos == 5) await otpBox6.FocusAsync();
            }
            else // backspace
            {
                if (pos == 2) await otpBox1.FocusAsync();
                if (pos == 3) await otpBox2.FocusAsync();
                if (pos == 4) await otpBox3.FocusAsync();
                if (pos == 5) await otpBox4.FocusAsync();
                if (pos == 6) await otpBox5.FocusAsync();
            }
        }


        public async Task HandleSubmit()
        {
            try
            {
                // Clear existing OTP inputs
                otp1 = otp2 = otp3 = otp4 = otp5 = otp6 = "";
                StateHasChanged();

                var result = await LoginServices.SendOTPAsync(loginViewModels.PhoneNumber);

                if (string.IsNullOrEmpty(result) || result == "FAILED" || result.StartsWith("ERROR"))
                {
                    ToastService.ShowError("Failed to resend OTP. Please try again.");
                }
                else
                {
                    // Show OTP in toast message
                    //ToastService.ShowSuccess($"OTP resent successfully: {result}");

                    ToastService.ShowSuccess($"OTP sent successfully: {result}", settings =>
                    {
                        settings.Timeout = 20;
                        settings.ShowProgressBar = true;
                    });
                }
            }
            catch (Exception ex)
            {
                ToastService.ShowError($"Error: {ex.Message}");
            }
        }

    }
}
