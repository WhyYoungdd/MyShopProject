using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<List<Order>> GetByUserEmailAsync(string userEmail);
        Task<Order?> GetByIdAsync(int orderId);
        Task<bool> SaveChangesAsync();
    }
}