namespace OrderManagementSystem.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public PaymentInfo? Payment { get; set; }
    public DeliveryInfo? Delivery { get; set; }
}

public class OrderItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public enum OrderStatus
{
    Pending,
    Processing,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}

public class PaymentInfo
{
    public int PaymentId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public enum PaymentStatus
{
    Pending,
    Processing,
    Completed,
    Failed
}

public class DeliveryInfo
{
    public int DeliveryId { get; set; }
    public string Address { get; set; } = string.Empty;
    public DeliveryStatus Status { get; set; }
    public DateTime EstimatedDelivery { get; set; }
}

public enum DeliveryStatus
{
    Pending,
    Prepared,
    InTransit,
    Delivered
}

