using OrderManagementSystem.Components;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Server;

/// <summary>
/// Сервер приложений - обрабатывает запросы клиентов и управляет логикой приложения
/// </summary>
public class ApplicationServer
{
    private readonly Database _database;
    private readonly PaymentController _paymentController;
    private readonly DeliveryController _deliveryController;
    private readonly OrderController _orderController;

    public ApplicationServer()
    {
        _database = new Database();
        _paymentController = new PaymentController(_database);
        _deliveryController = new DeliveryController(_database);
        _orderController = new OrderController(_database, _paymentController, _deliveryController);
    }

    public int ProcessOrderRequest(int customerId, List<OrderItem> items)
    {
        Console.WriteLine("[ApplicationServer] Получен запрос на создание заказа от клиента");
        return _orderController.CreateOrder(customerId, items);
    }

    public Order? GetOrderRequest(int orderId)
    {
        Console.WriteLine($"[ApplicationServer] Получен запрос на получение статуса заказа #{orderId}");
        return _orderController.GetOrderStatus(orderId);
    }

    public void ConnectToDatabase()
    {
        Console.WriteLine("[ApplicationServer] Подключение к серверу базы данных...");
        Console.WriteLine("[ApplicationServer] Подключение установлено");
    }
}

