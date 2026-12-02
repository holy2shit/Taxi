# Расчет стоимости поездки такси

Настольное приложение на C# (Windows Forms) с подключением базы данных Microsoft Access для расчета стоимости поездок и ведения журнала заказов.

## Версии проекта
* `Taxi_v1` — базовая версия: расчет стоимости по тарифу и километражу, добавление и удаление записей в журнале поездок.
* `Taxi_v2` — расширенная версия: учет доп. услуг и ночного коэффициента, фильтрация заказов, статистика выручки и сравнение стоимости по всем тарифам.

## Стек
* C# (.NET Framework 4.8)
* Windows Forms
* Microsoft Access (`.accdb`)
* Visual Studio 2022

## База данных (`Taxi_v1.accdb`)
* `Tariffs` (`Id_Tariff`, `Tariff_Name`, `BasePrice`, `PricePerKm`) — справочник тарифов.
* `Drivers` (`Id_Driver`, `Full_Name`, `Car_Info`) — водители и автомобили.
* `Trips` (`Id_Trip`, `Id_Tariff`, `Id_Driver`, `Distance`, `Total_Price`, `Trip_Date`) — журнал поездок.

