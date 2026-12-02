markdown
## 🏗 Архитектура
WebApplication1/
├── Models/ # Доменные модели (User, Product, Category, Cart, Order, Address, Payment)
├── Data/ # AppDbContext.cs
├── Repositories/ # Паттерн Repository (User, Category, Cart, Order)
├── Services/ # Бизнес-логика (Auth, Cart, Order, Discounts)
├── Validators/ # Валидация через классы (Email, Password, Register)
├── Pages/ # UI (Razor Pages)
└── Program.cs # Конфигурация + DI

text

**Принцип зависимостей:** `Pages → Services → Repositories → Models`.  
Модели **ни от чего не зависят** (чистый домен).

---

## 🗄 База данных

**10 «рабочих» таблиц** (+ служебная `__EFMigrationsHistory`):

| # | Таблица | Назначение |
|---|---------|-----------|
| 1 | `Users` | Пользователи (с ролью) |
| 2 | `Categories` | Категории товаров |
| 3 | `Products` | Товары (цена, объём, остаток) |
| 4 | `PasswordResetTokens` | Токены сброса пароля |
| 5 | `Carts` | Корзины пользователей |
| 6 | `CartItems` | Позиции корзин |
| 7 | `Orders` | Заказы (со скидкой и итогом) |
| 8 | `OrderItems` | Позиции заказов (snapshot) |
| 9 | `Addresses` | Адреса доставки |
| 10 | `Payments` | Платежи по заказам |

**Ключевые решения:**
- 💰 **`decimal(18,2)`** для всех денежных полей — точность до копеек.
- 📸 **Snapshot** в `OrderItems.ProductName` и `Price` — история заказов не зависит от изменения товаров.
- 🔗 **Каскадное удаление**: `Cart → CartItem`, `Order → OrderItem`, `Order → Payment`.

---

## 🎯 SOLID-принципы

### S — Single Responsibility (Единственная ответственность)
| Класс | Ответственность |
|-------|-----------------|
| `AuthService` | Только аутентификация |
| `CartService` | Только работа с корзиной |
| `OrderService` | Только оформление заказов |
| `EmailValidator` | Только валидация email |
| `PasswordValidationRule` | Только валидация пароля |

### O — Open/Closed (Открыт для расширения, закрыт для изменения)
- 🎁 **Strategy (скидки)**: новая скидка = **новый класс** `IDiscountStrategy`, без изменения `DiscountCalculator`.
- 🏭 **Factory (заказы)**: новый тип заказа = **новый класс** `IOrderFactory`.
- ✅ **Validators**: новый валидатор = **новый класс** `IValidator<T>`.

### L — Liskov Substitution (Подстановка Барбары Лисков)
- `NoDiscountStrategy` — **валидная замена** любой другой стратегии. Возвращает `0` скидки вместо `null`.

### I — Interface Segregation (Разделение интерфейсов)
- `ICartService` и `IOrderService` — **раздельные** интерфейсы, а не один «божественный» `IShopService`.

### D — Dependency Inversion (Инверсия зависимостей)
- `CartService` зависит от **`ICartRepository`** (интерфейс), а не от `CartRepository` (реализация).
- `AuthService` зависит от **`RegisterValidator`** (через DI).

---

## 🎨 Паттерны проектирования

### 1. Repository
**Где:** `Repositories/`  
**Что даёт:** отделяет домен от БД. `CartService` **не знает**, что данные хранятся в PostgreSQL — он работает с `ICartRepository`.

```csharp
public interface ICartRepository
{
    Task<Cart?> GetByUserEmailAsync(string userEmail);
    Task AddAsync(Cart cart);
    void Update(Cart cart);
    Task<bool> SaveChangesAsync();
}
2. Strategy
Где: Services/Discounts/
Что даёт: выбор алгоритма скидки во время выполнения. Добавление новой скидки — без изменения существующего кода.

Реализация:

IDiscountStrategy — интерфейс.

NoDiscountStrategy — без скидки (Null Object).

VolumeDiscountStrategy — за объём > 10 л (10%).

QuantityDiscountStrategy — за количество > 5 (7%).

LargeOrderDiscountStrategy — за сумму > 50 000 (5%).

DiscountCalculator — выбирает лучшую скидку из всех.

3. Factory
Где: Services/Orders/
Что даёт: инкапсулирует создание сложного объекта Order из Cart.
Логика OrderFactory.CreateOrder:

Считает SubTotal.

Применяет Strategy (лучшую скидку).

Создаёт OrderItem с snapshot имени и цены.

Возвращает готовый Order.

🚀 Запуск
bash
# 1. Клонировать
git clone https://github.com/WhyYoungdd/MyShopProject.git
cd MyShopProject

# 2. Настроить БД в appsettings.json
# "ConnectionStrings": {
#   "DefaultConnection": "Host=localhost;Port=5432;Database=MyShopDb;Username=postgres;Password=..."
# }

# 3. Применить миграции
dotnet ef database update

# 4. Запустить
dotnet run
Данные для входа
Админ: создайте пользователя через регистрацию, затем в БД:

sql
UPDATE "Users" SET "Role" = 'Admin' WHERE "Name" = 'your@email.com';
Покупатель: просто зарегистрируйтесь.

📊 Диаграммы
ER-диаграмма (10 таблиц) — diagrams/er-diagram.png

Use Case диаграмма — diagrams/use-case.png

Диаграмма классов — diagrams/class-diagram.png

📝 Лицензия
Учебный проект. Свободное использование в образовательных целях.

👤 Автор
WhyYoungdd — студент, 2026 год.

text