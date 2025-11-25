using OrderManagementSystem.Models;
using OrderManagementSystem.Server;
using OrderManagementSystem.Components;

namespace OrderManagementSystem.Client;

/// <summary>
/// Клиентское устройство - взаимодействие с пользовательским интерфейсом через клиентское приложение
/// </summary>
public class ClientDevice
{
    private readonly ApplicationServer _applicationServer;

    public ClientDevice(ApplicationServer applicationServer)
    {
        _applicationServer = applicationServer;
    }

    public void CreateOrder(int customerId)
    {
        Console.WriteLine("\n[ClientDevice] Клиент создает заказ...");
        
        var items = new List<OrderItem>
        {
            new() { ProductId = 1, ProductName = "Смартфон", Quantity = 1, Price = 30000 },
            new() { ProductId = 2, ProductName = "Чехол", Quantity = 1, Price = 1000 }
        };

        var orderId = _applicationServer.ProcessOrderRequest(customerId, items);
        Console.WriteLine($"[ClientDevice] Заказ #{orderId} отправлен на сервер");
    }

    public void CheckOrderStatus(int orderId)
    {
        Console.WriteLine($"\n[ClientDevice] Клиент запрашивает статус заказа #{orderId}...");
        var order = _applicationServer.GetOrderRequest(orderId);
        
        if (order != null)
        {
            Console.WriteLine($"[ClientDevice] Статус заказа: {order.Status}");
        }
    }
}

