namespace Lampose_Rider.Models
{
    public class UserAddressViewModel
    {
        public int ADDRESS_ID { get; set; }
        public int USER_ID { get; set; }
        public string ADDRESS_LINE1 { get; set; }
        public string LANDMARK { get; set; }
        public string CITY { get; set; }
        public string AREA { get; set; }
        public string PINCODE { get; set; }
        public decimal LATITUDE { get; set; }
        public decimal LONGITUDE { get; set; }
        public int IS_DEFAULT { get; set; }
        public string STATE { get; set; }
        public string ADDRESS_LINE2 { get; set; }
        public string ADDRESS_LABLE { get; set; }
    }
}
