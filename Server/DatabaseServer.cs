namespace OrderManagementSystem.Server;

/// <summary>
/// Сервер базы данных - хранит информацию о клиентах, заказах, товарах и платежах
/// </summary>
public class DatabaseServer
{
    public void Start()
    {
        Console.WriteLine("[DatabaseServer] Сервер базы данных запущен");
        Console.WriteLine("[DatabaseServer] Ожидание подключений...");
    }

    public void StoreData(string dataType, int id)
    {
        Console.WriteLine($"[DatabaseServer] Данные сохранены: {dataType} ID={id}");
    }

    public void RetrieveData(string dataType, int id)
    {
        Console.WriteLine($"[DatabaseServer] Данные получены: {dataType} ID={id}");
    }
}

