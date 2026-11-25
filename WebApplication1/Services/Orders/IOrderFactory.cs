using WebApplication1.Models;

namespace WebApplication1.Services.Orders
{
    /// <summary>
    /// Фабрика создания заказа из корзины.
    /// Инкапсулирует логику переноса позиций, применения скидок и расчёта итогов.
    /// </summary>
    public interface IOrderFactory
    {
        /// <summary>
        /// Создаёт новый заказ из корзины.
        /// Применяет скидки через Strategy, копирует данные товаров в OrderItem.
        /// </summary>
        /// <param name="cart">Корзина пользователя</param>
        /// <param name="userEmail">Email пользователя</param>
        /// <returns>Готовый объект заказа (не сохранён в БД!)</returns>
        Order CreateOrder(Cart cart, string userEmail);
    }
}