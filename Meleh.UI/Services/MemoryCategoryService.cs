using Meleh.Domain.Entities;
using Meleh.Domain.Models;

namespace Meleh.UI.Services
{
    public class MemoryCategoryService : ICategoryService
    {
        public Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Дома", NormalizedName = "houses" },
                new Category { Id = 2, Name = "Бани", NormalizedName = "baths" },
                new Category { Id = 3, Name = "Беседки", NormalizedName = "gazebos" }
            };
            var result = new ResponseData<List<Category>> { Data = categories };
            return Task.FromResult(result);
        }
    }
}
