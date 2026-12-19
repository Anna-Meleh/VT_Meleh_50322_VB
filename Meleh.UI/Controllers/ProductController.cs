using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.Controllers
{
    public class ProductController(
        ICategoryService categoryService,
        IProductService productService) : Controller
    {
        public async Task<IActionResult> Index(string? category)
        {
            var categoriesResponse = await categoryService.GetCategoryListAsync();
            if (!categoriesResponse.Success)
                return NotFound(categoriesResponse.ErrorMessage);

            ViewData["categories"] = categoriesResponse.Data;
            ViewData["currentCategory"] = string.IsNullOrEmpty(category)
                ? "Все"
                : categoriesResponse.Data.FirstOrDefault(c =>
                    c.NormalizedName == category)?.Name;

            var productResponse = await productService.GetProductListAsync(category);
            if (!productResponse.Success)
                return NotFound(productResponse.ErrorMessage);

            return View(productResponse.Data.Items);
        }
    }
}
