using WebApplication1.Models;
using WebApplication1.Repositories;
using WebApplication1.Services.Carts;

namespace WebApplication1.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderFactory _orderFactory;
        private readonly ICartService _cartService;

        public OrderService(
            ICartRepository cartRepository,
            IOrderRepository orderRepository,
            IOrderFactory orderFactory,
            ICartService cartService)
        {
            _cartRepository = cartRepository;
            _orderRepository = orderRepository;
            _orderFactory = orderFactory;
            _cartService = cartService;
        }

        public async Task<(bool IsSuccess, string ErrorMessage, Order? Order)> CheckoutAsync(string userEmail)
        {
            // 1. Получаем корзину
            var cart = await _cartRepository.GetByUserEmailAsync(userEmail);
            if (cart == null || cart.Items.Count == 0)
                return (false, "Корзина пуста", null);

            // 2. Фабрика создаёт заказ (Strategy применяется внутри)
            var order = _orderFactory.CreateOrder(cart, userEmail);

            // 3. Сохраняем заказ
            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            // 4. Очищаем корзину
            await _cartService.ClearCartAsync(userEmail);

            return (true, "", order);
        }

        public async Task<List<Order>> GetUserOrdersAsync(string userEmail)
        {
            return await _orderRepository.GetByUserEmailAsync(userEmail);
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId, string userEmail)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            // Проверка прав: только владелец может видеть заказ
            if (order == null || order.UserEmail != userEmail)
                return null;
            return order;
        }
    }
}