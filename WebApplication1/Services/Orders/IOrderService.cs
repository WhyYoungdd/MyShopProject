using WebApplication1.Models;

namespace WebApplication1.Services.Orders
{
    public interface IOrderService
    {
        Task<(bool IsSuccess, string ErrorMessage, Order? Order)> CheckoutAsync(string userEmail);
        Task<List<Order>> GetUserOrdersAsync(string userEmail);
        Task<Order?> GetOrderByIdAsync(int orderId, string userEmail);
    }
}