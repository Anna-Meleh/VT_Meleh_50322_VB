using Meleh.Domain.Entities;
using Meleh.Domain.Models;

namespace Meleh.UI.Services
{
    public class ApiCategoryService(HttpClient httpClient) : ICategoryService
    {
        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            try
            {
                using var result = await httpClient.GetAsync(httpClient.BaseAddress);
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadFromJsonAsync<ResponseData<List<Category>>>();
                    if (response != null)
                        return response;
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            catch (System.Text.Json.JsonException) { }

            return new ResponseData<List<Category>>
            {
                Success = false, ErrorMessage = "Ошибка чтения API. Проверьте запуск Meleh.API."
            };
        }
    }
}
