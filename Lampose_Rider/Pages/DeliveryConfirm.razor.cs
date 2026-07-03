using Blazored.LocalStorage;
using Lampose_Rider.Models;
using Lampose_Rider.Services;
using Lampose_Rider.Utilities;
using Microsoft.AspNetCore.Components;
using Partner_app.Services;
using Partner_app.ViewModels.Food;

namespace Lampose_Rider.Pages
{
    public partial class DeliveryConfirm
    {
        public int USER_ID;
        public int Rider_Id;
        [Parameter] public string OrderCode { get; set; }
        [Parameter] public string OStatusId { get; set; }
        [Parameter] public string Order_Id { get; set; }
        [Parameter] public string RestId { get; set; }
        [Parameter] public string OUserId { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IOrderMasterServices OrderMasterServices { get; set; }
        [Inject] IRiderResponseServices RiderResponseServices { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] IPaymentServices paymentServices { get; set; }
        public string Order_Code { get; set; }
        public int OrderStatusId { get; set; }
        public int OrderId { get; set; }
        OrderMasterViewModels OrderMasterVm = new OrderMasterViewModels();
        RestaurantUserViewModels RestaurantViewModels = new RestaurantUserViewModels();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        PaymentViewModels PaymentVM = new PaymentViewModels();
        public List<PaymentViewModels> PaymentItmLst = new List<PaymentViewModels>();
        public bool CollectCashpopup { get; set; }
        public bool ConformDelivery { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Rider.partner_token");
            Rider_Id = JwtHelper.GetRiderId(token);
            USER_ID = JwtHelper.GetUserId(token);

            Order_Code = EncodeAndDecode.DecodeFrom64(OrderCode);
            OrderStatusId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(OStatusId));
            OrderId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Order_Id));

            await GetOrderMaster_ById(OrderId);

            await Task.WhenAll(GetUser_ById(OrderMasterVm.USER_ID), GET_RESTAURANT_Master_BYID(OrderMasterVm.RESTAURANT_ID), Payments_ById_RIDER(OrderMasterVm.ORDER_ID, OrderMasterVm.USER_ID, "ORDERS"));
          
            if (OrderMasterVm.PAYMENT_TYPE == 32)
            {
                CollectCashpopup = true;
            }
            else
            {
                ConformDelivery = true;
            }
        }

        public async Task Payments_ById_RIDER(int ReferenceId, int UserId, string ReferenceType)
        {

            var result = await paymentServices.Payments_ById_RIDER( ReferenceId,  UserId,  ReferenceType);
            if (result != null)
            {
                PaymentVM = result;
            }
            StateHasChanged();
        }
        public async Task GetOrderMaster_ById(int ORDER_ID)
        {
            var result = await OrderMasterServices.GetOrderMaster_ById(ORDER_ID);
            if (result != null)
            {
                OrderMasterVm = result;
            }

            StateHasChanged();
        }

        public async Task HandleSumbit()
        {


            OrderMasterVm.ORDER_CODE = Order_Code;
            OrderMasterVm.ORDER_STATUS = OrderStatusId;
            OrderMasterVm.ORDER_ID = OrderId;
            OrderMasterVm.CANCEL_REASON = "";
            OrderMasterVm.CANCELLED_BY = "";
            OrderMasterVm.ORDER_TYPE = "";
            OrderMasterVm.SPECIAL_INSTRUCTIONS = "";
            OrderMasterVm.UserName = "";

            var result = await OrderMasterServices.UpdateOrderStatus(OrderMasterVm);


            PaymentVM.PaymentStatus ="COMPLETED";

            var result1 = await paymentServices.Payments_Add(PaymentVM);

            await RiderResponseServices.RiderOrderStatus(OrderMasterVm.ORDER_ID, Rider_Id, USER_ID, "COMPLETED");
            CollectCashpopup = false;
            ConformDelivery = false;
            Nav.NavigateTo($"/dashboard");
            StateHasChanged();

        }

        public async Task GET_RESTAURANT_Master_BYID(int RestaurantId)
        {

            var result = await RestaurantUserServices.Restaurant_ByID(RestaurantId);
            if (result != null)
            {
                RestaurantViewModels = result;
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
        public void cashcollected()
        {
            CollectCashpopup = false;
            ConformDelivery = true;
        }

     
    }
}
