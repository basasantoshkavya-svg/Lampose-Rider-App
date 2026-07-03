namespace Lampose_Rider.Models;

public class RiderProfile
{
    public string Name { get; set; } = "Ravi Kumar";
    public string Phone { get; set; } = "+91 98765 43210";
    public string Email { get; set; } = "ravi.kumar@email.com";
    public string City { get; set; } = "Hyderabad";
    public string RiderId { get; set; } = "LP-HYD-4521";
    public string VehicleNumber { get; set; } = "TS 09 EF 5678";
    public string VehicleModel { get; set; } = "Honda Activa 6G";
    public string VehicleType { get; set; } = "Bike";
    public double Rating { get; set; } = 4.9;
    public int TotalDeliveries { get; set; } = 2841;
    public int ExperienceMonths { get; set; } = 14;
    public string Level { get; set; } = "Gold";
    public bool IsKycVerified { get; set; } = true;
    public decimal WalletBalance { get; set; } = 3420m;
    public decimal TodayEarnings { get; set; } = 847m;
    public decimal WeekEarnings { get; set; } = 6840m;
    public decimal MonthEarnings { get; set; } = 18240m;
    public int TodayOrders { get; set; } = 14;
    public decimal TodayDistance { get; set; } = 38m;
}

public class Order
{
    public string Id { get; set; } = "";
    public string RestaurantName { get; set; } = "";
    public string RestaurantAddress { get; set; } = "";
    public string RestaurantEmoji { get; set; } = "🍜";
    public double RestaurantRating { get; set; } = 4.5;
    public string CustomerName { get; set; } = "";
    public string CustomerAddress { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public double DistanceKm { get; set; }
    public int EstimatedMinutes { get; set; }
    public decimal RiderEarnings { get; set; }
    public decimal OrderValue { get; set; }
    public bool IsCashOnDelivery { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public List<OrderItem> Items { get; set; } = new();
    public string DeliveryOtp { get; set; } = "7392";
    public int PrepMinutes { get; set; } = 5;
}

public class OrderItem
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
}

public enum OrderStatus
{
    Pending, Accepted, ArrivedAtRestaurant, PickedUp, Delivered, Rejected
}

public class Document
{
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Details { get; set; } = "";
    public DocumentStatus Status { get; set; }
}

public enum DocumentStatus { Valid, Expiring, Pending }

public class Transaction
{
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public string Icon { get; set; } = "";
    public decimal Amount { get; set; }
    public bool IsCredit { get; set; }
    public string Time { get; set; } = "";
    public string IconBg { get; set; } = "";
}

public class WeekDay
{
    public string Label { get; set; } = "";
    public decimal Amount { get; set; }
    public bool IsToday { get; set; }
}
