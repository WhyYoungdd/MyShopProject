using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services.Carts
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly AppDbContext _db;

        public CartService(ICartRepository cartRepository, AppDbContext db)
        {
            _cartRepository = cartRepository;
            _db = db;
        }

        public async Task<Cart> GetOrCreateCartAsync(string userEmail)
        {
            var cart = await _cartRepository.GetByUserEmailAsync(userEmail);
            if (cart != null)
                return cart;

            cart = new Cart
            {
                UserEmail = userEmail,
                CreatedAt = DateTime.UtcNow,
                Items = new List<CartItem>()
            };
            await _cartRepository.AddAsync(cart);
            await _cartRepository.SaveChangesAsync();
            return cart;
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> AddToCartAsync(string userEmail, int productId, int quantity)
        {
            if (quantity <= 0)
                return (false, "Количество должно быть больше 0");

            var product = await _db.Products.FindAsync(productId);
            if (product == null)
                return (false, "Товар не найден");

            var cart = await GetOrCreateCartAsync(userEmail);

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity
                });
            }

            _cartRepository.Update(cart);
            await _cartRepository.SaveChangesAsync();
            return (true, "Товар добавлен в корзину");
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> UpdateQuantityAsync(string userEmail, int cartItemId, int quantity)
        {
            if (quantity <= 0)
                return (false, "Количество должно быть больше 0");

            var cart = await _cartRepository.GetByUserEmailAsync(userEmail);
            if (cart == null)
                return (false, "Корзина не найдена");

            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null)
                return (false, "Позиция не найдена");

            item.Quantity = quantity;
            _cartRepository.Update(cart);
            await _cartRepository.SaveChangesAsync();
            return (true, "Количество обновлено");
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> RemoveItemAsync(string userEmail, int cartItemId)
        {
            var cart = await _cartRepository.GetByUserEmailAsync(userEmail);
            if (cart == null)
                return (false, "Корзина не найдена");

            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null)
                return (false, "Позиция не найдена");

            cart.Items.Remove(item);
            _cartRepository.Update(cart);
            await _cartRepository.SaveChangesAsync();
            return (true, "Позиция удалена");
        }

        public async Task ClearCartAsync(string userEmail)
        {
            var cart = await _cartRepository.GetByUserEmailAsync(userEmail);
            if (cart == null)
                return;

            cart.Items.Clear();
            _cartRepository.Update(cart);
            await _cartRepository.SaveChangesAsync();
        }
    }
}