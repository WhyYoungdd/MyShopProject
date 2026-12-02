using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Repositories;
using WebApplication1.Services;
using WebApplication1.Services.Discounts;
using WebApplication1.Services.Orders;
using WebApplication1.Services.Carts;
using WebApplication1.Validators;   

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// 1. Настройка БД
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Настройка сессий (для авторизации)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. Регистрация слоев (Репозитории и Сервисы)
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

// --- КАТЕГОРИИ ---
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// --- ВАЛИДАТОРЫ ДОБАВЛЕНО ---
builder.Services.AddSingleton<EmailValidator>();
builder.Services.AddSingleton<PasswordValidationRule>();
builder.Services.AddSingleton<RegisterValidator>();

// --- СТРАТЕГИИ СКИДОК ---
builder.Services.AddScoped<IDiscountStrategy, NoDiscountStrategy>();
builder.Services.AddScoped<IDiscountStrategy, VolumeDiscountStrategy>();
builder.Services.AddScoped<IDiscountStrategy, QuantityDiscountStrategy>();
builder.Services.AddScoped<IDiscountStrategy, LargeOrderDiscountStrategy>();

// --- КАЛЬКУЛЯТОР СКИДОК ---
builder.Services.AddScoped<DiscountCalculator>();

// --- ФАБРИКА ЗАКАЗОВ ---
builder.Services.AddScoped<IOrderFactory, OrderFactory>();

// --- КОРЗИНА И ЗАКАЗЫ ---
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Подключение сессий

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();