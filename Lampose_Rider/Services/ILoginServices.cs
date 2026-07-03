using Lampose_Rider.Models;
using static Lampose_Rider.Models.LoginViewModels;

namespace Lampose_Rider.Services
{
    public interface ILoginServices
    {
        Task<string> SendOTPAsync(string PhoneNumber);
        //Task<string> VerifyOTPLoginAsync(string PhoneNumber, string OTP);
        Task<LoginResponseViewModel> VerifyOTPAsync(LoginViewModels model);

        //Task<bool> VerifyOTPAsync(LoginViewModels model);
        #region MFMaster UserType

        Task<IList<MFViewModels>> GET_VEHICLE_TYPE_LIST();
        Task<IList<MFViewModels>> GET_GENDER_LIST();
        Task<bool> AddUpdateUser_MASTER(UserMasterViewModels UserMaster);
        Task<UserMasterViewModels> GetUser_ById(int USER_ID);

        Task<IList<UserMasterViewModels>> GetUser_List(int USER_ID);
        Task<IList<MFViewModels>> PartnerType_MASTERList();





        #endregion

        Task<IList<MFViewModels>> UserType_MASTERList();
    }
}
