namespace Lampose_Rider.Models
{
    public class PaymentViewModels
    {
        public int PaymentId { get; set; }
        public int ReferenceId { get; set; }
        public int UserId { get; set; }
        public int PaymentMethod { get; set; }
        public string PaymentGateway { get; set; }
        public string GatewayTransactionId { get; set; }
        public string GatewayOrderId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string PaymentStatus { get; set; }
        public string FailureReason { get; set; }
        public DateTime PaidAt { get; set; }
        public string ReferenceType { get; set; }


    }
}
