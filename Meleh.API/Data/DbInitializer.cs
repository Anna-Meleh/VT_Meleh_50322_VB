using Meleh.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Meleh.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.MigrateAsync();

            if (await context.Categories.AnyAsync() || await context.Buildings.AnyAsync())
                return;

            var uri = (app.Configuration["ApiBaseUrl"] ?? "https://localhost:7002/").TrimEnd('/') + "/";
            var categories = new Category[]
            {
                new() { Name = "Дома", NormalizedName = "houses" },
                new() { Name = "Бани", NormalizedName = "baths" },
                new() { Name = "Беседки", NormalizedName = "gazebos" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var buildings = new List<Building>
            {
                new Building
                {
                    Name = "Домокомплект №1", Price = 77000m,
                    Description = "Деревянный дом 13,0 × 8,3 м. Общая площадь — 88,9 м².",
                    Image = uri + "Images/house-1.jpg",
                    CategoryId = categories.First(c => c.NormalizedName == "houses").Id
                },
                new Building
                {
                    Name = "Домокомплект №2", Price = 52000m,
                    Description = "Деревянный дом 11,0 × 7,0 м. Общая площадь — 60,3 м².",
                    Image = uri + "Images/house-2.webp",
                    CategoryId = categories.First(c => c.NormalizedName == "houses").Id
                },
                new Building
                {
                    Name = "Баня из бруса", Price = 11400m,
                    Description = "Баня из бруса хвойных пород. Размер — 3,9 × 6,0 м.",
                    Image = uri + "Images/bath-1.jpg",
                    CategoryId = categories.First(c => c.NormalizedName == "baths").Id
                },
                new Building
                {
                    Name = "Баня из оцилиндрованного бревна", Price = 15480m,
                    Description = "Деревянная баня из оцилиндрованного бревна диаметром 200 мм.",
                    Image = uri + "Images/bath-2.jpg",
                    CategoryId = categories.First(c => c.NormalizedName == "baths").Id
                },
                new Building
                {
                    Name = "Беседка из оцилиндрованного бревна", Price = 3244.86m,
                    Description = "Беседка с кровлей из бревна диаметром 180 мм. Размер — 2,25 × 2,25 м.",
                    Image = uri + "Images/gazebo-1.jpeg",
                    CategoryId = categories.First(c => c.NormalizedName == "gazebos").Id
                },
                new Building
                {
                    Name = "Беседка из окорённого бревна", Price = 4843.80m,
                    Description = "Беседка из окорённого бревна диаметром 180 мм. Размер — 3,56 × 4,1 м.",
                    Image = uri + "Images/gazebo-2.png",
                    CategoryId = categories.First(c => c.NormalizedName == "gazebos").Id
                }
            };
            await context.Buildings.AddRangeAsync(buildings);
            await context.SaveChangesAsync();
        }
    }
}
