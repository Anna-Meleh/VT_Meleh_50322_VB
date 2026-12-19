using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Meleh.UI.Areas.Admin.Pages;

public abstract class BuildingFormPageModel(ICategoryService categoryService) : PageModel
{
    [BindProperty]
    public BuildingInput Building { get; set; } = new();
    [BindProperty]
    public IFormFile? Image { get; set; }
    public SelectList Categories { get; private set; } = new(Array.Empty<object>());
    public string? CurrentImage { get; protected set; }

    protected async Task LoadCategoriesAsync()
    {
        var response = await categoryService.GetCategoryListAsync();
        if (!response.Success)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось загрузить группы.");
            return;
        }
        Categories = new SelectList(response.Data, "Id", "Name", Building.CategoryId);
        if (Building.CategoryId != 0 && !response.Data.Any(c => c.Id == Building.CategoryId))
            ModelState.AddModelError("Building.CategoryId", "Выберите существующую группу.");
    }

    protected async Task ValidateImageAsync()
    {
        if (Image == null) return;
        if (Image.Length == 0 || Image.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(nameof(Image), "Выберите изображение размером от 1 байта до 5 МБ.");
            return;
        }
        using var buffer = new MemoryStream();
        await Image.CopyToAsync(buffer);
        if (AvatarImage.GetContentType(buffer.ToArray()) == null)
            ModelState.AddModelError(nameof(Image), "Выберите изображение PNG, JPEG, GIF или WebP.");
    }
}
