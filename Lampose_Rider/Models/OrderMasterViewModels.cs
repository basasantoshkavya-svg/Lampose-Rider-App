namespace Lampose_Rider.Models
{
    public class OrderMasterViewModels
    {
        public int ORDER_ID { get; set; }
        public string ORDER_CODE { get; set; }
        public int USER_ID { get; set; }
        public string UserName { get; set; } = "";
        public int RESTAURANT_ID { get; set; }
        public string ORDER_TYPE { get; set; } = "";
        public DateTime ORDER_DATE { get; set; }
        public decimal ITEM_TOTAL { get; set; }
        public decimal DELIVERY_CHARGES { get; set; }
        public decimal PLATFORM_FEE { get; set; }
        public decimal TAX_AMOUNT { get; set; }
        public decimal DISCOUNT_AMOUNT { get; set; }
        public decimal TOTAL_AMOUNT { get; set; }
        public int ORDER_STATUS { get; set; }
        public DateTime ACCEPTED_TIME { get; set; }
        public DateTime PREPARING_TIME { get; set; }
        public DateTime READY_TIME { get; set; }
        public DateTime DELIVERED_TIME { get; set; }
        public string SPECIAL_INSTRUCTIONS { get; set; } = "";
        public string CANCELLED_BY { get; set; } = "";
        public string CANCEL_REASON { get; set; } = "";
        public DateTime CANCELLED_DATE { get; set; }
        public decimal TaxGSTPercent { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal PackagingCharges { get; set; }
        public decimal DeliveryDistanceKm { get; set; }
        public int EstimatedDeliveryMin { get; set; }
        public int ActualDeliveryMin { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime ConfirmedAt { get; set; }
        public DateTime PreparingAt { get; set; }
        public DateTime ReadyAt { get; set; }
        public DateTime PickedUpAt { get; set; }
        public DateTime DeliveredAt { get; set; }
        public DateTime CancelledAt { get; set; }
        public int ADDRESS_ID { get; set; }
        public int COUPON_ID { get; set; }
        public int PAYMENT_TYPE { get; set; }
        public string RESTAURANT_Name { get; set; } = "";
        //public int NewStatus { get; set; } 
        public int OItemsCount { get; set; }
        public float LATITUDE { get; set; }
        public float LONGITUDE { get; set; }
    }

    public class OrderItemsViewModels
    {

        public int ORDER_ITEM_ID { get; set; }
        public int ORDER_ID { get; set; }
        public int MENU_ITEM_ID { get; set; }
        public string ITEM_NAME { get; set; }
        public int QUANTITY { get; set; }
        public decimal ITEM_PRICE { get; set; }
        public decimal TOTAL_PRICE { get; set; }
        public string SPECIAL_INSTRUCTIONS { get; set; }
        public int UNIT_ID { get; set; }

    }
    public class ObjOrderItemsViewModels
    {
        public int ORDER_ITEM_ID { get; set; }
        public int ORDER_ID { get; set; }
        public int MENU_ITEM_ID { get; set; }
        public string ITEM_NAME { get; set; }
        public int QUANTITY { get; set; }
        public decimal ITEM_PRICE { get; set; }
        public decimal TOTAL_PRICE { get; set; }
        public string SPECIAL_INSTRUCTIONS { get; set; }

    }
}
