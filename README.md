# Система управления заказами в интернет-магазине

Проект реализует систему управления заказами с двумя архитектурными представлениями:
1. Диаграмма компонентов (UML) - показывает логическую структуру системы
2. Диаграмма развертывания (UML) - показывает физическую архитектуру системы

## Структура проекта

```
Module4-Apps/
├── Components/          # Компоненты системы (Задание 1)
│   ├── UserInterface.cs
│   ├── OrderController.cs
│   ├── PaymentController.cs
│   ├── DeliveryController.cs
│   └── Database.cs
├── Models/              # Модели данных
│   └── Order.cs
├── Server/              # Серверные компоненты (Задание 2)
│   ├── ApplicationServer.cs
│   └── DatabaseServer.cs
├── Client/              # Клиентские компоненты (Задание 2)
│   └── ClientDevice.cs
├── Diagrams/            # UML диаграммы
│   ├── ComponentDiagram.puml
│   ├── ComponentDiagram.md
│   ├── DeploymentDiagram.puml
│   └── DeploymentDiagram.md
├── Program.cs           # Программа для Задания 1
├── ProgramDeployment.cs # Программа для Задания 2
└── OrderManagementSystem.csproj
```

## Задание 1: Диаграмма компонентов

### Компоненты системы

1. **UserInterface** - Пользовательский интерфейс для взаимодействия с системой
2. **OrderController** - Контроллер, управляющий заказами
3. **PaymentController** - Контроллер, управляющий платежами
4. **DeliveryController** - Контроллер, отвечающий за доставку
5. **Database** - База данных для хранения данных о заказах

### Взаимодействие компонентов

```
UserInterface → OrderController → PaymentController
                      ↓
                 DeliveryController
                      ↓
                   Database
```

### Запуск

```bash
dotnet run --project OrderManagementSystem.csproj
```

Или изменить точку входа в `Program.cs` и запустить:

```bash
dotnet run
```

## Задание 2: Диаграмма развертывания

### Узлы системы

1. **Client Device** - Клиентское устройство (ПК, планшет, смартфон)
   - Client Application - Клиентское приложение
   - User Interface - Пользовательский интерфейс

2. **Application Server** - Сервер приложений
   - Application Logic - Бизнес-логика приложения
   - OrderController - Контроллер заказов
   - PaymentController - Контроллер платежей
   - DeliveryController - Контроллер доставки

3. **Database Server** - Сервер базы данных
   - Database - База данных с таблицами: Orders, Payments, Deliveries, Customers

### Связи между узлами

- **Client Device ↔ Application Server**: HTTP/HTTPS протокол
- **Application Server ↔ Database Server**: SQL соединение

### Запуск

Измените точку входа в `ProgramDeployment.cs` и запустите:

```bash
dotnet run
```

## UML Диаграммы

Диаграммы созданы в формате PlantUML и находятся в папке `Diagrams/`:

- `ComponentDiagram.puml` - Диаграмма компонентов
- `DeploymentDiagram.puml` - Диаграмма развертывания


## Описание работы системы

### Процесс создания заказа

1. Пользователь через интерфейс создает заказ, выбирает товары и подтверждает покупку
2. OrderController обрабатывает заказ и передает его в систему оплаты
3. PaymentController проверяет и подтверждает платеж
4. DeliveryController организует доставку заказа
5. Database сохраняет всю информацию о заказах, оплате и доставке

### Статусы заказа

- **Pending** - Ожидает обработки
- **Processing** - В процессе обработки
- **Paid** - Оплачен
- **Shipped** - Отправлен
- **Delivered** - Доставлен
- **Cancelled** - Отменен

## Автор Ан Артур

Проект выполнен в рамках задания по проектированию UML диаграмм и реализации системы управления заказами.

