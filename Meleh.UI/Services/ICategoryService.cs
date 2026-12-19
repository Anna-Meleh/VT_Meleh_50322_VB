using Meleh.Domain.Entities;
using Meleh.Domain.Models;

namespace Meleh.UI.Services
{
    public interface ICategoryService
    {
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
