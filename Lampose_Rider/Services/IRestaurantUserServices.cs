using Partner_app.ViewModels.Food;

namespace Partner_app.Services
{
    public interface IRestaurantUserServices
    {

        Task<RestaurantUserViewModels> Restaurant_ByID(int RESTAURANT_ID);

    }
}
