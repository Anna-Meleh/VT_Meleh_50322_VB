using Meleh.Domain.Entities;
using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Meleh.UI.Areas.Admin.Pages;

public class DetailsModel(IProductService productService) : PageModel
{
    public Building Building { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Постройка не найдена.");
        Building = response.Data;
        return Page();
    }
}
