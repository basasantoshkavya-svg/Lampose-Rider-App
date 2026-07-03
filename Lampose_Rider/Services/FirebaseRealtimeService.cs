using System.Text;
using System.Text.Json;

namespace Lampose_Rider.Services
{
    public class FirebaseRealtimeService
    {
        private readonly HttpClient _httpClient;

        // FIREBASE DATABASE URL
        private readonly string firebaseUrl =
            "https://inventory-application-36077-default-rtdb.asia-southeast1.firebasedatabase.app";

        public FirebaseRealtimeService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // SEND LIVE LOCATION TO FIREBASE
        public async Task UpdateRiderLocation(
            FirebaseRiderTracking model)
        {
            var url =
                $"{firebaseUrl}/RiderTracking/Order_{model.OrderId}.json";

            var json =
                JsonSerializer.Serialize(model);

            var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

            await _httpClient.PutAsync(
                url,
                content);
        }
    }

    public class FirebaseRiderTracking
    {
        public int RiderId { get; set; }

        public int OrderId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}