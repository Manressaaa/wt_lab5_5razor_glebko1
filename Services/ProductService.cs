using wt_lab5_5razor_glebko.Models;

namespace wt_lab5_5razor_glebko.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Ноутбук", Category = "Компьютеры", Price = 2500, IsAvailable = true },
        new Product { Id = 2, Name = "Мышь", Category = "Аксессуары", Price = 80, IsAvailable = true },
        new Product { Id = 3, Name = "Клавиатура", Category = "Аксессуары", Price = 150, IsAvailable = false },
        new Product { Id = 4, Name = "Монитор", Category = "Компьютеры", Price = 800, IsAvailable = true },
        new Product { Id = 5, Name = "Коврик для мыши", Category = "Аксессуары", Price = 25, IsAvailable = true }
    };

    public List<Product> GetAll() => _products.OrderBy(p => p.Id).ToList();

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public void Add(Product product)
    {
        product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        _products.Add(product);
    }

    public void Update(Product product)
    {
        var existing = GetById(product.Id);
        if (existing != null)
        {
            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Price = product.Price;
            existing.IsAvailable = product.IsAvailable;
        }
    }

    public void Delete(int id)
    {
        var product = GetById(id);
        if (product != null) _products.Remove(product);
    }

    public IEnumerable<Product> Search(string? query, string? category, bool? onlyAvailable)
    {
        var result = _products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
            result = result.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(category))
            result = result.Where(p => p.Category == category);
        if (onlyAvailable.HasValue && onlyAvailable.Value)
            result = result.Where(p => p.IsAvailable);

        return result.ToList();
    }
}