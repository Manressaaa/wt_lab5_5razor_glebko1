using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using wt_lab5_5razor_glebko.Services;

namespace wt_lab5_5razor_glebko.Pages.Products;

public class ExportModel : PageModel
{
    private readonly IProductService _productService;

    public ExportModel(IProductService productService)
    {
        _productService = productService;
    }

    public IActionResult OnGet()
    {
        var sb = new StringBuilder();
        sb.AppendLine("ID;Название;Категория;Цена;В наличии");
        foreach (var p in _productService.GetAll())
        {
            sb.AppendLine($"{p.Id};{p.Name};{p.Category};{p.Price};{(p.IsAvailable ? "Да" : "Нет")}");
        }

        // Добавляем BOM для корректного открытия в Excel
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "products_export.csv");
    }
}