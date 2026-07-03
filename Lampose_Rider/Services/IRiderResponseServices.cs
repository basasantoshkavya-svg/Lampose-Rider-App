using Lampose_Rider.Models;

namespace Lampose_Rider.Services
{
    public interface IRiderResponseServices
    {
        Task<bool> AddRiderLogin(RiderResponseViewModels RiderLoginVm);
        Task<int> AssignNearByRider(int OrderId, int RestaurantId, float Latitude, float Longitude);
        Task<bool> RiderLocation(int RiderId, float Latitude, float Longitude);
        Task<bool> RiderOrderStatus(int OrderId, int RiderId, string Type);
        Task<RiderResponseViewModels> GetRiderLoginByRiderId(int Rider_Id);
        Task<List<RiderResponseViewModels>> AssignNearByRiderList(int OrderId, int RestaurantId, float Latitude, float Longitude);

        Task<bool> RiderOrderStatus(int OrderId, int RiderId, int UserId, string Type);

        Task<RiderResponseViewModels> Rider_Order_Assign_ById(int RiderId);
    }
}
