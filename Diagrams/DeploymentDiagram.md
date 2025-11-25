# Диаграмма развертывания (UML)

## Описание

Диаграмма развертывания показывает физическую архитектуру системы с распределением компонентов по различным узлам (нодам).

## Узлы системы

1. **Client Device** - Клиентское устройство
   - Client Application - Клиентское приложение
   - User Interface - Пользовательский интерфейс

2. **Application Server** - Сервер приложений
   - Application Logic - Бизнес-логика приложения
   - OrderController - Контроллер заказов
   - PaymentController - Контроллер платежей
   - DeliveryController - Контроллер доставки

3. **Database Server** - Сервер базы данных
   - Database - База данных
     - Orders - Таблица заказов
     - Payments - Таблица платежей
     - Deliveries - Таблица доставок
     - Customers - Таблица клиентов

## Связи между узлами

- **Client Device ↔ Application Server**: HTTP/HTTPS протокол
- **Application Server ↔ Database Server**: SQL соединение

## Файл PlantUML

Диаграмма создана в формате PlantUML и находится в файле `DeploymentDiagram.puml`.

Для просмотра диаграммы можно использовать:
- [PlantUML Online](http://www.plantuml.com/plantuml/uml/)
- VS Code с расширением PlantUML
- IntelliJ IDEA с плагином PlantUML

