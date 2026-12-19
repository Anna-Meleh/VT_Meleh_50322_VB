using Meleh.Domain.Entities;
using Meleh.Domain.Models;

namespace Meleh.UI.Services
{
    public class ApiProductService(HttpClient httpClient, IConfiguration config) : IProductService
    {
        public async Task<ResponseData<ListModel<Building>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            var queryData = new Dictionary<string, string?>
            {
                ["pageNo"] = pageNo.ToString(),
                ["pageSize"] = config.GetValue<int>("ItemsPerPage").ToString()
            };
            if (!string.IsNullOrEmpty(categoryNormalizedName))
                queryData.Add("category", categoryNormalizedName);
            var query = QueryString.Create(queryData);

            try
            {
                using var result = await httpClient.GetAsync(httpClient.BaseAddress + query.Value);
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadFromJsonAsync<ResponseData<ListModel<Building>>>();
                    if (response != null)
                        return response;
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            catch (System.Text.Json.JsonException) { }

            return new ResponseData<ListModel<Building>>
            {
                Success = false, ErrorMessage = "Ошибка чтения API. Проверьте запуск Meleh.API."
            };
        }

        public async Task<ResponseData<Building>> GetProductByIdAsync(int id)
        {
            try
            {
                using var result = await httpClient.GetAsync(id.ToString());
                if (result.IsSuccessStatusCode)
                {
                    var building = await result.Content.ReadFromJsonAsync<Building>();
                    if (building != null)
                        return new ResponseData<Building> { Data = building };
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            catch (System.Text.Json.JsonException) { }
            return new ResponseData<Building> { Success = false, ErrorMessage = "Объект не найден или API недоступен." };
        }

        // В этой работе контроллеры API принимают JSON. Передача файлов будет добавлена отдельно.
        public async Task<ResponseData<Building>> CreateProductAsync(Building product, IFormFile? formFile)
        {
            if (formFile != null)
                return new ResponseData<Building> { Success = false, ErrorMessage = "Загрузка файлов через API пока не реализована." };
            using var result = await httpClient.PostAsJsonAsync(string.Empty, product);
            if (result.IsSuccessStatusCode)
            {
                var building = await result.Content.ReadFromJsonAsync<Building>();
                if (building != null)
                    return new ResponseData<Building> { Data = building };
            }
            return new ResponseData<Building> { Success = false, ErrorMessage = "Ошибка создания объекта через API." };
        }

        public async Task UpdateProductAsync(int id, Building product, IFormFile? formFile)
        {
            if (formFile != null)
                throw new NotSupportedException("Загрузка файлов через API пока не реализована.");
            using var result = await httpClient.PutAsJsonAsync(id.ToString(), product);
            result.EnsureSuccessStatusCode();
        }

        public async Task DeleteProductAsync(int id)
        {
            using var result = await httpClient.DeleteAsync(id.ToString());
            result.EnsureSuccessStatusCode();
        }
    }
}
