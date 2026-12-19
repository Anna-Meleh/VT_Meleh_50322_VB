using Meleh.Domain.Entities;
using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Meleh.UI.Areas.Admin.Pages;

public class DeleteModel(IProductService productService) : PageModel
{
    public Building Building { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Постройка не найдена.");
        Building = response.Data;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Постройка не найдена.");
        Building = response.Data;
        try
        {
            await productService.DeleteProductAsync(id);
            return RedirectToPage("./Index");
        }
        catch (HttpRequestException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
        catch (TaskCanceledException) { ModelState.AddModelError(string.Empty, "API не ответил. Повторите попытку."); }
        return Page();
    }
}
