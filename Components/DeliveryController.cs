using OrderManagementSystem.Models;

namespace OrderManagementSystem.Components;

/// <summary>
/// Контроллер доставки - управляет логистикой
/// </summary>
public class DeliveryController
{
    private readonly Database _database;

    public DeliveryController(Database database)
    {
        _database = database;
    }

    public DeliveryInfo OrganizeDelivery(int orderId, string customerName)
    {
        Console.WriteLine($"[DeliveryController] Организация доставки для заказа #{orderId}");

        var delivery = new DeliveryInfo
        {
            Address = $"Адрес доставки для {customerName}",
            Status = DeliveryStatus.Pending,
            EstimatedDelivery = DateTime.Now.AddDays(3)
        };

        _database.SaveDelivery(delivery);

        // Симуляция подготовки к доставке
        PrepareDelivery(delivery);

        return delivery;
    }

    private void PrepareDelivery(DeliveryInfo delivery)
    {
        Console.WriteLine($"[DeliveryController] Подготовка доставки #{delivery.DeliveryId}");
        delivery.Status = DeliveryStatus.Prepared;
        Console.WriteLine($"[DeliveryController] Доставка #{delivery.DeliveryId} подготовлена, ожидается доставка: {delivery.EstimatedDelivery:dd.MM.yyyy}");
    }

    public void UpdateDeliveryStatus(int deliveryId, DeliveryStatus status)
    {
        Console.WriteLine($"[DeliveryController] Обновление статуса доставки #{deliveryId} на {status}");
    }
}

