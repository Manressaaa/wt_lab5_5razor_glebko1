using wt_lab5_5razor_glebko.Models;

namespace wt_lab5_5razor_glebko.Services;

public interface IProductService
{
    List<Product> GetAll();
    Product? GetById(int id);
    void Add(Product product);
    void Update(Product product);
    void Delete(int id);
    IEnumerable<Product> Search(string? query, string? category, bool? onlyAvailable);
}