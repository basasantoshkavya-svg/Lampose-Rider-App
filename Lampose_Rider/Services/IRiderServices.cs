using Lampose_Rider.Models;

namespace Lampose_Rider.Services
{
    public interface IRiderServices
    {

        Task<bool> ADDUPDATE_RIDER_MASTER(RiderViewModels RiderVm);
        Task<IList<RiderViewModels>> Get_RiderMaster_List();
        Task<RiderViewModels> Get_RiderMaster_ById(int Rider_Id, int UserId);

        Task<IList<MFViewModels>> GET_VEHICLE_TYPE_LIST();
        Task<UserAddressViewModel> GetUserAddress_ById(int ADDRESS_ID);
       

    }
}
