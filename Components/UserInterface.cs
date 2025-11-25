using OrderManagementSystem.Models;

namespace OrderManagementSystem.Components;

/// <summary>
/// Пользовательский интерфейс - взаимодействие с пользователем
/// </summary>
public class UserInterface
{
    private readonly OrderController _orderController;

    public UserInterface(OrderController orderController)
    {
        _orderController = orderController;
    }

    public void CreateOrder(int customerId)
    {
        Console.WriteLine("\n=== Создание нового заказа ===");
        Console.WriteLine($"Клиент ID: {customerId}");

        // Симуляция выбора товаров пользователем
        var items = new List<OrderItem>
        {
            new() { ProductId = 1, ProductName = "Ноутбук", Quantity = 1, Price = 50000 },
            new() { ProductId = 2, ProductName = "Мышь", Quantity = 2, Price = 1500 }
        };

        Console.WriteLine("\nВыбранные товары:");
        foreach (var item in items)
        {
            Console.WriteLine($"  - {item.ProductName} x{item.Quantity} = {item.Price * item.Quantity:C}");
        }

        var total = items.Sum(i => i.Price * i.Quantity);
        Console.WriteLine($"\nОбщая сумма: {total:C}");

        Console.WriteLine("\nПодтверждение покупки...");
        var orderId = _orderController.CreateOrder(customerId, items);

        Console.WriteLine($"\nЗаказ #{orderId} создан и обрабатывается...");
    }

    public void CheckOrderStatus(int orderId)
    {
        Console.WriteLine($"\n=== Проверка статуса заказа #{orderId} ===");
        var order = _orderController.GetOrderStatus(orderId);

        if (order != null)
        {
            Console.WriteLine($"Статус заказа: {order.Status}");
            if (order.Payment != null)
            {
                Console.WriteLine($"Статус оплаты: {order.Payment.Status}");
            }
            if (order.Delivery != null)
            {
                Console.WriteLine($"Статус доставки: {order.Delivery.Status}");
                Console.WriteLine($"Ожидаемая доставка: {order.Delivery.EstimatedDelivery:dd.MM.yyyy}");
            }
        }
        else
        {
            Console.WriteLine("Заказ не найден");
        }
    }
}

