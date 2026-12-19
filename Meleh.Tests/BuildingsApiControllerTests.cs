using Meleh.API.Controllers;
using Meleh.API.Data;
using Meleh.API.Services;
using Meleh.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Meleh.Tests;

public class BuildingsApiControllerTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly DbContextOptions<AppDbContext> options;
    private readonly ImageStorage images = new(Substitute.For<IWebHostEnvironment>(), NullLogger<ImageStorage>.Instance);

    public BuildingsApiControllerTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        using var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        var houses = new Category { Name = "Дома", NormalizedName = "houses" };
        var baths = new Category { Name = "Бани", NormalizedName = "baths" };
        context.Categories.AddRange(houses, baths);
        context.Buildings.AddRange(Enumerable.Range(1, 5).Select(i => new Building
        { Name = "Постройка " + i, Description = "Описание", Price = 100 * i, Category = i <= 2 ? houses : baths }));
        context.SaveChanges();
    }

    public void Dispose() => connection.Dispose();

    [Theory]
    [InlineData("houses", 2)]
    [InlineData("baths", 3)]
    public async Task ControllerFiltersCategory(string category, int count)
    {
        using var context = new AppDbContext(options);
        var result = (await new BuildingsController(context, images).GetBuildings(category)).Value!;
        Assert.True(result.Success);
        Assert.Equal(count, result.Data.Items.Count);
        Assert.All(result.Data.Items, item => Assert.Equal(category, item.Category!.NormalizedName));
    }

    [Theory]
    [InlineData(2, 3)]
    [InlineData(3, 2)]
    [InlineData(5, 1)]
    public async Task ControllerReturnsCorrectPagesCount(int size, int expected)
    {
        using var context = new AppDbContext(options);
        var result = (await new BuildingsController(context, images).GetBuildings(null, 1, size)).Value!;
        Assert.Equal(expected, result.Data.TotalPages);
    }

    [Fact]
    public async Task ControllerReturnsCorrectSecondPage()
    {
        using var context = new AppDbContext(options);
        int[] expected = await context.Buildings.OrderBy(b => b.Id).Skip(3).Select(b => b.Id).ToArrayAsync();
        var result = (await new BuildingsController(context, images).GetBuildings(null, 2)).Value!;
        Assert.Equal(2, result.Data.CurrentPage);
        Assert.Equal(2, result.Data.Items.Count);
        Assert.Equal(expected, result.Data.Items.Select(b => b.Id));
    }

    [Fact]
    public async Task ControllerReturnsLastPageForExcessivePageNumber()
    {
        using var context = new AppDbContext(options);
        var result = (await new BuildingsController(context, images).GetBuildings(null, 99)).Value!;
        Assert.Equal(2, result.Data.CurrentPage);
        Assert.Equal(2, result.Data.Items.Count);
    }

    [Fact]
    public async Task ControllerReportsEmptyCategory()
    {
        using var context = new AppDbContext(options);
        var result = (await new BuildingsController(context, images).GetBuildings("missing")).Value!;
        Assert.False(result.Success);
        Assert.Empty(result.Data.Items);
        Assert.Equal("Нет объектов в выбранной категории", result.ErrorMessage);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 0)]
    public async Task ControllerRejectsInvalidPageArguments(int page, int size)
    {
        using var context = new AppDbContext(options);
        var result = await new BuildingsController(context, images).GetBuildings(null, page, size);
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
