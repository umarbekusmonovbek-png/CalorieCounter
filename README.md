CalorieCounter



Приложение для подсчета калорий и ведения дневника питания.



Функциональность



Учет дневного рациона питания



База данных продуктов



Календарь питания с навигацией по дням



Настройка целевых показателей калорий и БЖУ



Статистика и отслеживание прогресса



Редактирование и удаление приемов пищи



Архитектура



Проект построен по принципам Clean Architecture:



Domain - сущности и бизнес-логика



Application - use cases и интерфейсы



Infrastructure - реализация репозиториев, работа с базой данных



Presentation.WPF - пользовательский интерфейс



Технологии



.NET 8.0



WPF (Windows Presentation Foundation)



Entity Framework Core 9.0



SQLite



Dependency Injection



xUnit - тестирование



Moq - мокирование зависимостей



Entity Framework Core InMemory - тестовая база данных



Структура проекта



CalorieCounter/

src/

&nbsp; CalorieCounter.Domain/ - бизнес-сущности и логика

&nbsp; CalorieCounter.Application/ - use cases и интерфейсы

&nbsp; CalorieCounter.Infrastructure/ - реализация репозиториев и БД

&nbsp; CalorieCounter.Presentation.WPF/ - пользовательский интерфейс

tests/

&nbsp; CalorieCounter.UnitTests/ - модульные и интеграционные тесты

&nbsp;   Domain/ - тесты бизнес-логики

&nbsp;   Application/ - тесты use cases

&nbsp;   Infrastructure/ - тесты репозиториев

&nbsp; CalorieCounter.IntegrationTests/ - интеграционные тесты

README.md



Сущности



Product - продукт питания (калории, белки, жиры, углеводы)



DailyNutrition - дневной рацион



Meal - прием пищи (завтрак, обед, ужин)



MealItem - продукт в приеме пищи с указанием веса



UserProfile - профиль пользователя и целевые показатели



CalorieCalculator - калькулятор калорий и норм



Установка и запуск



Убедитесь, что установлен .NET 8.0 SDK



Клонируйте репозиторий



Откройте решение CalorieCounter.sln в Visual Studio 2022 или выше



Восстановите NuGet пакеты



Соберите решение



Запустите проект CalorieCounter.Presentation.WPF



Тестирование



Проект полностью покрыт автоматическими тестами:



Domain тесты - тестирование бизнес-логики и сущностей

\- ProductTests - тесты продуктов

\- MealItemTests - тесты элементов питания

\- MealTests - тесты приемов пищи

\- DailyNutritionTests - тесты дневного рациона

\- CalorieCalculatorTests - тесты калькулятора калорий



Application тесты - тестирование use cases

\- AddMealCommandTests - тесты добавления приемов пищи

\- DeleteMealCommandTests - тесты удаления приемов пищи

\- EditMealCommandTests - тесты редактирования приемов пищи

\- GetDailyNutritionQueryTests - тесты получения дневного рациона

\- CreateProductCommandTests - тесты создания продуктов

\- GetAllProductsQueryTests - тесты получения списка продуктов

\- CalculateProductCaloriesQueryTests - тесты расчета калорий



Infrastructure тесты - тестирование репозиториев

\- ProductRepositoryTests - тесты репозитория продуктов

\- DailyNutritionRepositoryTests - тесты репозитория дневного рациона



Для запуска тестов выполните команду в корне решения:

dotnet test



Использование



Добавьте продукты в базу данных через раздел "Продукты"



Настройте целевые показатели в разделе "Настройки"



Добавляйте приемы пищи через раздел "Рацион питания"



Отслеживайте прогресс в календаре и дневном рационе



База данных



При первом запуске автоматически создается база данных SQLite (calories.db) в папке приложения с тестовыми данными продуктов.



Разработка



Проект использует Clean Architecture для разделения ответственности:

\- Domain слой не зависит от внешних библиотек

\- Application слой содержит бизнес-правила

\- Infrastructure слой реализует взаимодействие с внешними системами

\- Presentation слой отвечает за пользовательский интерфейс



Все слои покрыты автоматическими тестами для обеспечения надежности и упрощения рефакторинга.

