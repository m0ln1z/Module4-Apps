# Диаграмма компонентов (UML)

## Описание

Диаграмма компонентов показывает архитектуру системы управления заказами в интернет-магазине и взаимодействие между компонентами.

## Компоненты системы

1. **UserInterface** - Пользовательский интерфейс для взаимодействия с системой
2. **OrderController** - Контроллер, управляющий заказами
3. **PaymentController** - Контроллер, управляющий платежами
4. **DeliveryController** - Контроллер, отвечающий за доставку
5. **Database** - База данных для хранения данных о заказах

## Взаимодействие компонентов

```
UserInterface → OrderController → PaymentController
                      ↓
                 DeliveryController
                      ↓
                   Database
```

## Файл PlantUML

Диаграмма создана в формате PlantUML и находится в файле `ComponentDiagram.puml`.

Для просмотра диаграммы можно использовать:
- [PlantUML Online](http://www.plantuml.com/plantuml/uml/)
- VS Code с расширением PlantUML
- IntelliJ IDEA с плагином PlantUML

