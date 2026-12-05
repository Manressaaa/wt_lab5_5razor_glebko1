using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_glebko.Models;
using wt_lab5_5razor_glebko.Services;

namespace wt_lab5_5razor_glebko.Pages.Products;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;

    public IndexModel(IProductService productService)
    {
        _productService = productService;
    }

    public List<Product> Products { get; set; } = new();

    public void OnGet()
    {
        Products = _productService.GetAll();
    }

    // Обработчик для AJAX-запроса
    public IActionResult OnPostToggleAvailability(int id)
    {
        var product = _productService.GetById(id);
        if (product == null) return NotFound();

        product.IsAvailable = !product.IsAvailable;
        _productService.Update(product);

        // Возвращаем JSON (без перезагрузки страницы)
        return new JsonResult(new { success = true, isAvailable = product.IsAvailable });
    }
}