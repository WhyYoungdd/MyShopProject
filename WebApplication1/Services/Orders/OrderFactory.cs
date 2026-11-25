using WebApplication1.Models;
using WebApplication1.Services.Discounts;

namespace WebApplication1.Services.Orders
{
    public class OrderFactory : IOrderFactory
    {
        private readonly DiscountCalculator _discountCalculator;

        // DI подставит DiscountCalculator (Strategy)
        public OrderFactory(DiscountCalculator discountCalculator)
        {
            _discountCalculator = discountCalculator;
        }

        public Order CreateOrder(Cart cart, string userEmail)
        {
            // 1. Базовая сумма без скидки
            var subTotal = cart.Total;

            // 2. Применяем лучшую скидку через Strategy
            var (strategy, discount) = _discountCalculator.CalculateBest(cart);

            // 3. Создаём заказ
            var order = new Order
            {
                UserEmail = userEmail,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.New,
                SubTotal = subTotal,
                Discount = discount,
                Total = subTotal - discount,
                DiscountName = discount > 0 ? strategy.Name : null,
                Items = new List<OrderItem>()
            };

            // 4. Переносим позиции корзины в заказ (snapshot!)
            foreach (var cartItem in cart.Items)
            {
                if (cartItem.Product == null)
                    continue;

                order.Items.Add(new OrderItem
                {
                    ProductId = cartItem.Product.Id,
                    ProductName = cartItem.Product.Name,   // snapshot имени
                    Price = cartItem.Product.Price,        // snapshot цены
                    Quantity = cartItem.Quantity
                });
            }

            return order;
        }
    }
}