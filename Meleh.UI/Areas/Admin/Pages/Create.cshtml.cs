using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.Areas.Admin.Pages;

public class CreateModel(ICategoryService categoryService, IProductService productService)
    : BuildingFormPageModel(categoryService)
{
    public async Task OnGetAsync() => await LoadCategoriesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadCategoriesAsync();
        await ValidateImageAsync();
        if (!ModelState.IsValid) return Page();
        var response = await productService.CreateProductAsync(Building.ToEntity(), Image);
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось создать постройку.");
            return Page();
        }
        return RedirectToPage("./Index");
    }
}
