namespace Lampose_Rider.Models
{
    public class RiderViewModels
    {
        public int Rider_Id { get; set; }
        public int UserId { get; set; }
        public int ZoneId { get; set; }
        public int VehicleType { get; set; }
        public string VehicleNumber { get; set; }
        public string DrivingLicenseNo { get; set; }
        public DateTime? LicenseEpireDate { get; set; }
        public string AadhaarNumber { get; set; }
        public string PanNumber { get; set; }
        public decimal CurrentLatitude { get; set; }
        public decimal CurrentLongitude { get; set; }
        public int is_Available { get; set; }
        public int ApprovalStatus { get; set; }
        public decimal AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public int TotalDeliveries { get; set; }
        public decimal TotalEarnings { get; set; }
        public string aadhar_image { get; set; }
        public string profile_image { get; set; }
        public string license_image { get; set; }
        public int is_verified { get; set; }
        public int is_submit { get; set; }
        public string WhatsAPP_Number { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public string aadhar_back_image { get; set; }
        public string license_back_image { get; set; }
        public string pan_image { get; set; }
        public string pan_back_image { get; set; }
    }



   
    public class LiveUrlViewModel
    {
        //public string LiveURL { get; set; } = "http://localhost:5146";
        //public string LiveURL { get; set; } = "https://localhost:44300";
      //public string LiveURL { get; set; } = "https://localhost:7002";
        public string LiveURL { get; set; } = "https://lamposeapi.thekgtech.com";

    }
}
