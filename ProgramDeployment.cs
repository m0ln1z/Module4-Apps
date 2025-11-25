using OrderManagementSystem.Server;
using OrderManagementSystem.Client;

namespace OrderManagementSystem;

/// <summary>
/// Программа для демонстрации системы развертывания
/// </summary>
class ProgramDeployment
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Система управления заказами (Развертывание) ===\n");

        // Запуск сервера базы данных
        var databaseServer = new DatabaseServer();
        databaseServer.Start();

        // Запуск сервера приложений
        var applicationServer = new ApplicationServer();
        applicationServer.ConnectToDatabase();

        // Клиентское устройство подключается к серверу
        var clientDevice = new ClientDevice(applicationServer);

        // Демонстрация работы клиента
        int customerId = 1;
        clientDevice.CreateOrder(customerId);

        System.Threading.Thread.Sleep(1000);

        clientDevice.CheckOrderStatus(1);

        Console.WriteLine("\n=== Демонстрация развертывания завершена ===");
    }
}

