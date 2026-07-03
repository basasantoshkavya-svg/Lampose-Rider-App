using System.ComponentModel.DataAnnotations;

namespace Partner_app.ViewModels.Food
{
    public class RestaurantUserViewModels
    {
        public int RESTAURANT_ID { get; set; }
        public int USER_ID { get; set; }
        public int GROUP_ID { get; set; }
        public string RESTAURANT_CODE { get; set; } = "";
        public string RESTAURANT_NAME { get; set; }
        public int RESTAURANT_TYPE_ID { get; set; }
        public string CONTACT_PERSON { get; set; }
        public string GST_NUMBER { get; set; } = "";
        public string FSSAI_LICENSE { get; set; } = "";
        public TimeSpan? OPENING_TIME { get; set; }
        public TimeSpan? CLOSING_TIME { get; set; }
        public int IS_OPEN { get; set; }
        public int IS_VERIFIED { get; set; }
        //public DateTime VERIFIED_DATE { get; set; } 
        public string VERIFIED_DATE { get; set; } = "";
        public int VERIFIED_BY { get; set; }
        public decimal AVERAGE_RATING { get; set; }
        public int TOTAL_REVIEWS { get; set; }
        public int TOTAL_ORDERS { get; set; }
        public decimal MIN_PRICE { get; set; }
        public decimal MAX_PRICE { get; set; }
        public decimal DELIVERY_RADIUS_KM { get; set; }
        public decimal MIN_ORDER_VALUE { get; set; }
        public int SUPPORTS_SUBSCRIPTION { get; set; }
        public int SUPPORTS_DINE_IN { get; set; }
        public string PAN { get; set; } = "";
        public int ZoneId { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string AddressLine1 { get; set; } = "";
        public string AddressLine2 { get; set; } = "";
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        public string PinCode { get; set; } = "";
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal PackagingCharges { get; set; }
        public int TotalRatings { get; set; }
        public string WhatsApp_Number { get; set; } = "";
        public int CUISINE_ID { get; set; }
        public int IS_SUBMIT { get; set; }
        public int ACTIVE { get; set; }
        public decimal DISTANCE_KM { get; set; }
    }

}
