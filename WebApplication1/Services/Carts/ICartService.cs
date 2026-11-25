using WebApplication1.Models;

namespace WebApplication1.Services.Carts
{
    public interface ICartService
    {
        Task<Cart> GetOrCreateCartAsync(string userEmail);
        Task<(bool IsSuccess, string ErrorMessage)> AddToCartAsync(string userEmail, int productId, int quantity);
        Task<(bool IsSuccess, string ErrorMessage)> UpdateQuantityAsync(string userEmail, int cartItemId, int quantity);
        Task<(bool IsSuccess, string ErrorMessage)> RemoveItemAsync(string userEmail, int cartItemId);
        Task ClearCartAsync(string userEmail);
    }
}