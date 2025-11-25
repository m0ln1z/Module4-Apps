using OrderManagementSystem.Models;

namespace OrderManagementSystem.Components;

/// <summary>
/// Контроллер заказов - управляет процессом создания и обработки заказов
/// </summary>
public class OrderController
{
    private readonly Database _database;
    private readonly PaymentController _paymentController;
    private readonly DeliveryController _deliveryController;

    public OrderController(Database database, PaymentController paymentController, DeliveryController deliveryController)
    {
        _database = database;
        _paymentController = paymentController;
        _deliveryController = deliveryController;
    }

    public int CreateOrder(int customerId, List<OrderItem> items)
    {
        Console.WriteLine($"[OrderController] Создание заказа для клиента {customerId}");

        var order = new Order
        {
            CustomerId = customerId,
            Items = items,
            TotalAmount = items.Sum(i => i.Price * i.Quantity),
            Status = OrderStatus.Pending
        };

        var orderId = _database.SaveOrder(order);
        order.Id = orderId;

        // Передаем заказ в систему оплаты
        ProcessPayment(order);

        return orderId;
    }

    private void ProcessPayment(Order order)
    {
        Console.WriteLine($"[OrderController] Передача заказа #{order.Id} в систему оплаты");
        order.Status = OrderStatus.Processing;
        _database.UpdateOrder(order);

        var paymentResult = _paymentController.ProcessPayment(order.Id, order.TotalAmount);

        if (paymentResult.Status == PaymentStatus.Completed)
        {
            order.Payment = paymentResult;
            order.Status = OrderStatus.Paid;
            _database.UpdateOrder(order);

            // После успешной оплаты организуем доставку
            OrganizeDelivery(order);
        }
        else
        {
            Console.WriteLine($"[OrderController] Платеж для заказа #{order.Id} не прошел");
            order.Status = OrderStatus.Cancelled;
            _database.UpdateOrder(order);
        }
    }

    private void OrganizeDelivery(Order order)
    {
        Console.WriteLine($"[OrderController] Организация доставки для заказа #{order.Id}");
        var customer = _database.GetCustomer(order.CustomerId);
        var deliveryInfo = _deliveryController.OrganizeDelivery(order.Id, customer?.Name ?? "Клиент");

        order.Delivery = deliveryInfo;
        _database.UpdateOrder(order);
    }

    public Order? GetOrderStatus(int orderId)
    {
        return _database.GetOrder(orderId);
    }
}

