using Lampose_Rider.Models;

namespace Lampose_Rider.Services;

public class AppState
{
    public bool ShowNewOrder { get; set; } = false;
   
    public void OpenNewOrder()
    {
        ShowNewOrder = true;
        NotifyStateChanged();
    }

    public void CloseNewOrder()
    {
        ShowNewOrder = false;
        NotifyStateChanged();
    }

    public RiderProfile Rider { get; set; } = new();
    public bool IsOnline { get; set; } = true;
    public bool IsLoggedIn { get; set; } = false;
    public Order? ActiveOrder { get; set; }
    public Order? IncomingOrder { get; set; }

    public event Action? OnChange;
    public void NotifyStateChanged() => OnChange?.Invoke();

    public Order GetSampleIncomingOrder() => new Order
    {
        Id = "LP4521",
        RestaurantName = "Noodle House",
        RestaurantAddress = "Plot 42, Road 12, Jubilee Hills",
        RestaurantEmoji = "🍜",
        RestaurantRating = 4.7,
        CustomerName = "Ravi Sharma",
        CustomerAddress = "Flat 203, Banjara Hills, Hyderabad",
        CustomerPhone = "+91 90000 11111",
        DistanceKm = 2.4,
        EstimatedMinutes = 12,
        RiderEarnings = 74,
        OrderValue = 480,
        IsCashOnDelivery = true,
        PrepMinutes = 5,
        DeliveryOtp = "7392",
        Items = new List<OrderItem>
        {
            new() { Name = "Chicken Noodle Bowl", Quantity = 1 },
            new() { Name = "Spring Rolls", Quantity = 2 },
            new() { Name = "Coke 750ml", Quantity = 1 }
        }
    };

    public Order GetActiveOrder() => new Order
    {
        Id = "LP4521",
        RestaurantName = "Pizza Paradise",
        RestaurantAddress = "Shop 5, Road 3, Banjara Hills",
        RestaurantEmoji = "🍕",
        RestaurantRating = 4.6,
        CustomerName = "Arjun Mehta",
        CustomerAddress = "Flat 101, Green Valley, Kondapur",
        CustomerPhone = "+91 97000 22222",
        DistanceKm = 1.2,
        EstimatedMinutes = 8,
        RiderEarnings = 58,
        OrderValue = 340,
        IsCashOnDelivery = false,
        Status = OrderStatus.Accepted,
        DeliveryOtp = "4821",
        Items = new List<OrderItem>
        {
            new() { Name = "Margherita Pizza (M)", Quantity = 1 },
            new() { Name = "Garlic Bread", Quantity = 2 }
        }
    };

    public List<WeekDay> GetWeekData() => new()
    {
        new() { Label = "Mon", Amount = 980 },
        new() { Label = "Tue", Amount = 756 },
        new() { Label = "Wed", Amount = 1204 },
        new() { Label = "Thu", Amount = 634 },
        new() { Label = "Fri", Amount = 1419 },
        new() { Label = "Sat", Amount = 848 },
        new() { Label = "Sun", Amount = 847, IsToday = true }
    };

    public List<Document> GetDocuments() => new()
    {
        new() { Name = "Driving Licence", Icon = "fas fa-id-card", Details = "DL2018 0123456 · Exp: Mar 2028", Status = DocumentStatus.Valid },
        new() { Name = "RC Book", Icon = "fas fa-file-alt", Details = "TS09EF5678 · Valid", Status = DocumentStatus.Valid },
        new() { Name = "Insurance", Icon = "fas fa-shield-halved", Details = "Exp: Nov 2025 — Renew soon!", Status = DocumentStatus.Expiring },
        new() { Name = "Aadhaar Card", Icon = "fas fa-address-card", Details = "•••• •••• 5612", Status = DocumentStatus.Valid },
    };

    public List<Transaction> GetTransactions() => new()
    {
        new() { Title = "Payout Transferred", Subtitle = "To HDFC ••••6789 · Today 9:00 AM", Icon = "fas fa-credit-card", Amount = 2400, IsCredit = false, Time = "9:00 AM", IconBg = "#e6f9f5" },
        new() { Title = "Order #LP4521", Subtitle = "Noodle House · 2:14 PM", Icon = "fas fa-shopping-bag", Amount = 74, IsCredit = true, Time = "2:14 PM", IconBg = "#fff1f0" },
        new() { Title = "Order #LP4518", Subtitle = "Pizza Paradise · 12:45 PM", Icon = "fas fa-pizza-slice", Amount = 58, IsCredit = true, Time = "12:45 PM", IconBg = "#fff3e0" },
        new() { Title = "Surge Bonus", Subtitle = "Peak hour bonus · 1:00 PM", Icon = "fas fa-bolt", Amount = 120, IsCredit = true, Time = "1:00 PM", IconBg = "#e3f2fd" },
        new() { Title = "Daily Target Bonus", Subtitle = "20 orders completed · Yesterday", Icon = "fas fa-bullseye", Amount = 500, IsCredit = true, Time = "Yesterday", IconBg = "#e6f9f5" },
    };
}
