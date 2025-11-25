using OrderManagementSystem.Models;

namespace OrderManagementSystem.Components;

/// <summary>
/// Контроллер оплаты - обрабатывает транзакции
/// </summary>
public class PaymentController
{
    private readonly Database _database;

    public PaymentController(Database database)
    {
        _database = database;
    }

    public PaymentInfo ProcessPayment(int orderId, decimal amount)
    {
        Console.WriteLine($"[PaymentController] Обработка платежа для заказа #{orderId}, сумма: {amount:C}");

        var payment = new PaymentInfo
        {
            Amount = amount,
            Status = PaymentStatus.Processing,
            ProcessedAt = DateTime.Now
        };

        // Симуляция проверки платежа
        bool paymentSuccessful = ValidatePayment(amount);

        if (paymentSuccessful)
        {
            payment.Status = PaymentStatus.Completed;
            Console.WriteLine($"[PaymentController] Платеж для заказа #{orderId} успешно обработан");
        }
        else
        {
            payment.Status = PaymentStatus.Failed;
            Console.WriteLine($"[PaymentController] Платеж для заказа #{orderId} отклонен");
        }

        _database.SavePayment(payment);
        return payment;
    }

    private bool ValidatePayment(decimal amount)
    {
        // Симуляция проверки платежа (в реальной системе здесь была бы проверка карты, баланса и т.д.)
        // Для демонстрации считаем платеж успешным, если сумма > 0
        return amount > 0;
    }
}

