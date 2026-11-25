using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserEmailAsync(string userEmail);
        Task AddAsync(Cart cart);
        void Update(Cart cart);
        Task<bool> SaveChangesAsync();
    }
}