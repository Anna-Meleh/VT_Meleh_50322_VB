using Meleh.Domain.Entities;
using Meleh.Domain.Models;
using Meleh.UI.Controllers;
using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace Meleh.Tests;

public class ProductControllerTests
{
    private readonly ICategoryService categories = Substitute.For<ICategoryService>();
    private readonly IProductService products = Substitute.For<IProductService>();
    private readonly List<Category> categoryList = new()
    {
        new() { Id = 1, Name = "Дома", NormalizedName = "houses" },
        new() { Id = 2, Name = "Бани", NormalizedName = "baths" },
        new() { Id = 3, Name = "Беседки", NormalizedName = "gazebos" }
    };

    public ProductControllerTests()
    {
        categories.GetCategoryListAsync().Returns(Task.FromResult(new ResponseData<List<Category>> { Data = categoryList }));
        products.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>()).Returns(Task.FromResult(
            new ResponseData<ListModel<Building>> { Data = new() { Items = new() { new() { Id = 10, Name = "Дом" } } } }));
    }

    [Fact]
    public async Task IndexPutsCategoriesToViewData()
    {
        var controller = new ProductController(categories, products);
        var view = Assert.IsType<ViewResult>(await controller.Index(null));
        Assert.Same(categoryList, view.ViewData["categories"]);
        Assert.Equal("Все", view.ViewData["currentCategory"]);
        Assert.Single(Assert.IsType<ListModel<Building>>(view.Model).Items);
    }

    [Theory]
    [InlineData("houses", "Дома")]
    [InlineData("baths", "Бани")]
    [InlineData("gazebos", "Беседки")]
    public async Task IndexSetsCorrectCurrentCategory(string normalizedName, string name)
    {
        var controller = new ProductController(categories, products);
        var view = Assert.IsType<ViewResult>(await controller.Index(normalizedName, 2));
        Assert.Equal(name, view.ViewData["currentCategory"]);
        await products.Received(1).GetProductListAsync(normalizedName, 2);
    }

    [Fact]
    public async Task IndexReturnsCategoryErrorAsNotFound()
    {
        categories.GetCategoryListAsync().Returns(Task.FromResult(new ResponseData<List<Category>>
        { Success = false, ErrorMessage = "Ошибка групп" }));
        var controller = new ProductController(categories, products);
        var result = Assert.IsType<NotFoundObjectResult>(await controller.Index(null));
        Assert.Equal("Ошибка групп", result.Value);
        await products.DidNotReceive().GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>());
    }

    [Fact]
    public async Task IndexReturnsProductErrorAsNotFound()
    {
        products.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>()).Returns(Task.FromResult(
            new ResponseData<ListModel<Building>> { Success = false, ErrorMessage = "Ошибка построек" }));
        var controller = new ProductController(categories, products);
        var result = Assert.IsType<NotFoundObjectResult>(await controller.Index("houses"));
        Assert.Equal("Ошибка построек", result.Value);
    }
}
