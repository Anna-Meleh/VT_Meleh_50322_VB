using Meleh.Domain.Entities;
using Meleh.Domain.Models;

namespace Meleh.UI.Services
{
    public interface IProductService
    {
        Task<ResponseData<ListModel<Building>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1);
        Task<ResponseData<Building>> GetProductByIdAsync(int id);
        Task UpdateProductAsync(int id, Building product, IFormFile? formFile);
        Task DeleteProductAsync(int id);
        Task<ResponseData<Building>> CreateProductAsync(Building product, IFormFile? formFile);
    }
}
