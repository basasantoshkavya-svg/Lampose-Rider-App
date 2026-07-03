using Lampose_Rider.Models;

namespace Lampose_Rider.Services
{
    public interface IOrderMasterServices
    {
        Task<bool> PlaceOrder(OrderMasterViewModels Order, List<ObjOrderItemsViewModels> ObjOrderItemsViewModels);

        Task<IList<OrderMasterViewModels>> GetListOfOrderMaster(int USER_ID);
        Task<IList<OrderMasterViewModels>> GetListOf_OrderMaster_By_RestId(int RESTAURANT_ID, int id, string SEARCH_TEXT);
        Task<IList<OrderItemsViewModels>> GETLIST_ORDER_ITEMS(int ORDER_ID);

        Task<OrderMasterViewModels> GetOrderMaster_ById(int ORDER_ID);
        Task<bool> UpdateOrderStatus(OrderMasterViewModels Order);
        Task<OrderMasterViewModels> GET_POP_FOOD_ORDER_BYID(int RESTAURANT_ID, int ORDER_STATUS);

    }
}
