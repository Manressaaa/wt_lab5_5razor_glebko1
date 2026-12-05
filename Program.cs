using wt_lab5_5razor_glebko.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.MapGet("/api/products", (IProductService service, string? query) =>
{
    if (string.IsNullOrWhiteSpace(query))
    {
        return Results.Ok(service.GetAll());
    }
    return Results.Ok(service.Search(query, null, null));
});

app.Run();
var app = builder.Build();

// ... стандартный код UseStaticFiles, UseRouting и т.д.
app.MapRazorPages();

// Настройка порта для Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");