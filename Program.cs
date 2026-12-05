using wt_lab5_5razor_glebko.Services; // Ваш namespace

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Регистрация нашего сервиса
builder.Services.AddSingleton<IProductService, ProductService>();

var app = builder.Build(); // <-- ПЕРЕМЕННАЯ APP ОБЪЯВЛЯЕТСЯ ТУТ (один раз)

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

// Минимальный API для Live Search
app.MapGet("/api/products", (IProductService service, string? query) =>
{
    if (string.IsNullOrWhiteSpace(query))
    {
        return Results.Ok(service.GetAll());
    }
    return Results.Ok(service.Search(query, null, null));
});

// НАСТРОЙКА ПОРТА ДЛЯ RENDER
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}"); // <-- Здесь используется та же переменная app