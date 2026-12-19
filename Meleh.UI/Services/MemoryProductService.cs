using Meleh.Domain.Entities;
using Meleh.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.Services
{
    public class MemoryProductService : IProductService
    {
        List<Building> _buildings = new();
        List<Category> _categories;
        IConfiguration _config;

        public MemoryProductService(
            [FromServices] IConfiguration config,
            ICategoryService categoryService)
        {
            _config = config;
            _categories = categoryService.GetCategoryListAsync().Result.Data;
            SetupData();
        }

        private void SetupData()
        {
            _buildings = new List<Building>
            {
                new Building
                {
                    Id = 1, Name = "Домокомплект №1", Price = 77000m,
                    Description = "Деревянный дом 13,0 × 8,3 м. Общая площадь — 88,9 м².",
                    Image = "/images/catalog/house-1.jpg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "houses")!.Id
                },
                new Building
                {
                    Id = 2, Name = "Домокомплект №2", Price = 52000m,
                    Description = "Деревянный дом 11,0 × 7,0 м. Общая площадь — 60,3 м².",
                    Image = "/images/catalog/house-2.webp",
                    CategoryId = _categories.Find(c => c.NormalizedName == "houses")!.Id
                },
                new Building
                {
                    Id = 3, Name = "Баня из бруса", Price = 11400m,
                    Description = "Баня из бруса хвойных пород. Размер — 3,9 × 6,0 м.",
                    Image = "/images/catalog/bath-1.jpg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "baths")!.Id
                },
                new Building
                {
                    Id = 4, Name = "Баня из оцилиндрованного бревна", Price = 15480m,
                    Description = "Деревянная баня из оцилиндрованного бревна диаметром 200 мм.",
                    Image = "/images/catalog/bath-2.jpg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "baths")!.Id
                },
                new Building
                {
                    Id = 5, Name = "Беседка из оцилиндрованного бревна", Price = 3244.86m,
                    Description = "Беседка с кровлей из бревна диаметром 180 мм. Размер — 2,25 × 2,25 м.",
                    Image = "/images/catalog/gazebo-1.jpeg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "gazebos")!.Id
                },
                new Building
                {
                    Id = 6, Name = "Беседка из окорённого бревна", Price = 4843.80m,
                    Description = "Беседка из окорённого бревна диаметром 180 мм. Размер — 3,56 × 4,1 м.",
                    Image = "/images/catalog/gazebo-2.png",
                    CategoryId = _categories.Find(c => c.NormalizedName == "gazebos")!.Id
                }
            };

            foreach (var building in _buildings)
            {
                building.Category = _categories.Find(c => c.Id == building.CategoryId);
                building.Category!.Buildings.Add(building);
            }
        }

        public Task<ResponseData<ListModel<Building>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            var result = new ResponseData<ListModel<Building>>();
            int? categoryId = null;

            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                categoryId = _categories.Find(c =>
                    c.NormalizedName.Equals(categoryNormalizedName))?.Id;
                if (categoryId == null)
                {
                    result.Success = false;
                    result.ErrorMessage = "Категория не найдена";
                    return Task.FromResult(result);
                }
            }

            var data = _buildings
                .Where(b => categoryId == null || b.CategoryId.Equals(categoryId))
                .ToList();

            if (data.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбранной категории";
                return Task.FromResult(result);
            }

            // Размер страницы читаем из appsettings.json.
            int pageSize = _config.GetSection("ItemsPerPage").Get<int>();
            if (pageSize <= 0)
                throw new InvalidOperationException("ItemsPerPage должно быть больше нуля.");

            int totalPages = (int)Math.Ceiling(data.Count / (double)pageSize);
            if (pageNo < 1 || pageNo > totalPages)
            {
                result.Success = false;
                result.ErrorMessage = "Страница не найдена";
                return Task.FromResult(result);
            }

            var listData = new ListModel<Building>
            {
                Items = data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };
            result.Data = listData;
            return Task.FromResult(result);
        }

        // Реализация остальных операций понадобится в следующих лабораторных.
        public Task<ResponseData<Building>> GetProductByIdAsync(int id)
            => throw new NotImplementedException();

        public Task UpdateProductAsync(int id, Building product, IFormFile? formFile)
            => throw new NotImplementedException();

        public Task DeleteProductAsync(int id)
            => throw new NotImplementedException();

        public Task<ResponseData<Building>> CreateProductAsync(Building product, IFormFile? formFile)
            => throw new NotImplementedException();
    }
}
