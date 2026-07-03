using Blazored.LocalStorage;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;

namespace Lampose_Rider.Pages
{
    public partial class BusinessDetails
    {
        RiderViewModels RiderVm = new RiderViewModels();
        public List<RiderViewModels> RiderViewModels = new List<RiderViewModels>();
        BankDetailsViewModels bankdetailvm = new BankDetailsViewModels();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        public List<UserMasterViewModels> GridData = new List<UserMasterViewModels>();
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IRiderServices RiderServices { get; set; }
        [Inject] IBankDetaiServices BankDetailsServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        bool isUserEdit = false;
        bool isRiderEdit = false;
        bool isBankEdit = false;
        bool isTimingEdit = false;

        public int USER_ID=1;
        public int Rider_Id = 1;

        protected override async Task OnInitializedAsync()
        {
           // var token = await localStorage.GetItemAsync<string>("Lampose.food.partner_token");
           // USER_ID = JwtHelper.GetUserId(token);
            //Rider_Id = JwtHelper.Get_RiderMaster_ById(token);


            await Task.WhenAll(GetUser_ById(USER_ID), Get_RiderMaster_ById(Rider_Id));
            //await GetUser_ById(USER_ID);

            //await GET_RESTAURANT_Master_BYID(USER_ID);

        }



        public async Task Get_RiderMaster_ById(int Rider_Id)
        {

            var result = await RiderServices .Get_RiderMaster_ById( 0, USER_ID);
            if (result != null)
            {
                RiderVm = result;
            }

            //var result = await RestaurantUserServices.GETLIST_RESTAURANTMaster(USER_ID);
            //if (result != null)
            //{
            //    restaurantUserViewModels = result.ToList();
            //    restaurantUserView = restaurantUserViewModels.FirstOrDefault();
            //}

            var result1 = await BankDetailsServices.BANK_DETAILS_BYID_USER(USER_ID);
            if (result1 != null)
            {
                bankdetailvm = result1;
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



        #region SaveUser
        public async Task HandleSumbit()
        {

            var UserForm = new UserMasterViewModels
            {
                UserID = USER_ID,
                User_Type_Id = UserVM.User_Type_Id,
                FirstName = UserVM.FirstName ?? "",
                LastName = UserVM.LastName ?? "",
                PhoneNumber = UserVM.PhoneNumber,
                Email = UserVM.Email,
                //DateOfBirth = UserVM.DateOfBirth,
                DateOfBirth = DateTime.Today,
                UserName = UserVM.UserName,
                Password = UserVM.Password,
                ProfileImage = UserVM.ProfileImage ?? "",
                Gender = UserVM.Gender ?? "",
                LoginTime = UserVM.LoginTime,
                IsEmailVerified = UserVM.IsEmailVerified,
                IsPhoneVerified = UserVM.IsPhoneVerified,

            };
            var result = await LoginServices.AddUpdateUser_MASTER(UserForm);
            isUserEdit = false;

            StateHasChanged();
        }
        #endregion
        #region save Rider
        public async Task SaveRider()
        {
            RiderVm.UserId = USER_ID;

            var result = await RiderServices.ADDUPDATE_RIDER_MASTER(RiderVm);

            isRiderEdit = false;
            isTimingEdit = false;

            StateHasChanged();
        }
        #endregion
        #region save bankdetails
        //public async Task SaveBankDetails()
        //{
        //    bankdetailvm.USER_ID = USER_ID;

        //    var result = await BankDetailsServices.ADDUPDATE_BANKDETAILS(bankdetailvm);

        //    isBankEdit = false;
        //    StateHasChanged();
        //}
        #endregion

        public async Task SaveBankDetails()
        {
            var result1 = await BankDetailsServices.ADDUPDATE_BANKDETAILS(bankdetailvm);
              
            StateHasChanged();
        }



        public void EnableEdit(string section)
        {
            isUserEdit = false;
            isRiderEdit = false;
            isBankEdit = false;
            isTimingEdit = false;
            switch (section)
            {
                case "user":
                    isUserEdit = true;
                    break;

                case "rider":
                    isRiderEdit = true;
                    break;

                case "bank":
                    isBankEdit = true;
                    break;

                case "timing":
                    isTimingEdit = true;
                    break;
                case "BackToProfile":
                    NavigationManager.NavigateTo($"/profile");
                    break;
            }
        }
    }
}
