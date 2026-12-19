using System.ComponentModel.DataAnnotations;
using Meleh.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.Areas.Admin.Pages;

// В форме редактируются только эти поля; Id, URL картинки и Category не принимаются из формы.
public class BuildingInput
{
    [Required(ErrorMessage = "Введите название.")]
    [StringLength(200)]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите описание.")]
    [StringLength(2000)]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Цена должна быть от 0 до 1 000 000 000 BYN.")]
    [Display(Name = "Цена, BYN")]
    [ModelBinder(BinderType = typeof(FormDecimalModelBinder))]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите группу.")]
    [Display(Name = "Группа")]
    public int CategoryId { get; set; }

    public Building ToEntity(int id = 0, string? image = null) => new()
    { Id = id, Name = Name, Description = Description, Price = Price, CategoryId = CategoryId, Image = image };

    public static BuildingInput FromEntity(Building value) => new()
    { Name = value.Name, Description = value.Description, Price = value.Price, CategoryId = value.CategoryId };
}
