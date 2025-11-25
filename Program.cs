using OrderManagementSystem.Components;

namespace OrderManagementSystem;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Система управления заказами в интернет-магазине ===\n");

        // Инициализация компонентов системы
        var database = new Database();
        var paymentController = new PaymentController(database);
        var deliveryController = new DeliveryController(database);
        var orderController = new OrderController(database, paymentController, deliveryController);
        var userInterface = new UserInterface(orderController);

        // Демонстрация работы системы
        int customerId = 1;
        userInterface.CreateOrder(customerId);

        // Небольшая задержка для демонстрации асинхронной обработки
        System.Threading.Thread.Sleep(1000);

        // Проверка статуса заказа
        var orderId = 1;
        userInterface.CheckOrderStatus(orderId);

        Console.WriteLine("\n=== Демонстрация завершена ===");
    }
}

