using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.Areas.Admin.Pages;

public class EditModel(ICategoryService categoryService, IProductService productService)
    : BuildingFormPageModel(categoryService)
{
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Постройка не найдена.");
        Building = BuildingInput.FromEntity(response.Data);
        CurrentImage = response.Data.Image;
        await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success) return NotFound(response.ErrorMessage ?? "Постройка не найдена.");
        CurrentImage = response.Data.Image;
        await LoadCategoriesAsync();
        await ValidateImageAsync();
        if (!ModelState.IsValid) return Page();
        try
        {
            await productService.UpdateProductAsync(id, Building.ToEntity(id, CurrentImage), Image);
            return RedirectToPage("./Index");
        }
        catch (HttpRequestException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
        catch (TaskCanceledException) { ModelState.AddModelError(string.Empty, "API не ответил. Повторите попытку."); }
        return Page();
    }
}
