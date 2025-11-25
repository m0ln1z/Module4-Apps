using OrderManagementSystem.Models;

namespace OrderManagementSystem.Components;

/// <summary>
/// Компонент базы данных для хранения информации о клиентах, заказах и платежах
/// </summary>
public class Database
{
    private readonly Dictionary<int, Order> _orders = new();
    private readonly Dictionary<int, Customer> _customers = new();
    private int _orderIdCounter = 1;
    private int _paymentIdCounter = 1;
    private int _deliveryIdCounter = 1;

    public int SaveOrder(Order order)
    {
        order.Id = _orderIdCounter++;
        _orders[order.Id] = order;
        Console.WriteLine($"[Database] Заказ #{order.Id} сохранен в базе данных");
        return order.Id;
    }

    public Order? GetOrder(int orderId)
    {
        _orders.TryGetValue(orderId, out var order);
        return order;
    }

    public void UpdateOrder(Order order)
    {
        if (_orders.ContainsKey(order.Id))
        {
            _orders[order.Id] = order;
            Console.WriteLine($"[Database] Заказ #{order.Id} обновлен в базе данных");
        }
    }

    public void SavePayment(PaymentInfo payment)
    {
        payment.PaymentId = _paymentIdCounter++;
        Console.WriteLine($"[Database] Платеж #{payment.PaymentId} сохранен в базе данных");
    }

    public void SaveDelivery(DeliveryInfo delivery)
    {
        delivery.DeliveryId = _deliveryIdCounter++;
        Console.WriteLine($"[Database] Информация о доставке #{delivery.DeliveryId} сохранена в базе данных");
    }

    public Customer? GetCustomer(int customerId)
    {
        _customers.TryGetValue(customerId, out var customer);
        if (customer == null)
        {
            // Создаем тестового клиента, если его нет
            customer = new Customer { Id = customerId, Name = $"Клиент {customerId}" };
            _customers[customerId] = customer;
        }
        return customer;
    }
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

