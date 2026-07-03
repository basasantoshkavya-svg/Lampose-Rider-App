namespace Lampose_Rider.Models
{
    public class RiderResponseViewModels
    {
        public int PrimaryKeyId { get; set; }
        public int OrderId { get; set; }
        public int RiderId { get; set; }
        public int RiderResponseStatus { get; set; }
        public int Online_Offline_Status { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public int Rider_Available_Status { get; set; }
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public int AssignStatus { get; set; }
        public int UserId { get; set; }
    }
}
