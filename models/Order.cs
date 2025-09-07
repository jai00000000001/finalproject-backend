namespace TruYum.Api.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public DateTime PlacedAt { get; set; }
        public string Status { get; set; } = "Pending";
        public int EstimatedMinutes { get; set; } = 30;

        public string DeliveryPartner { get; set; } = "John Doe";
        public string DeliveryPhone { get; set; } = "9876543210";
        public string DeliveryVehicle { get; set; } = "Bike";

        public List<OrderItem> Items { get; set; } = new();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
