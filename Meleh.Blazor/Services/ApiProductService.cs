using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Meleh.Domain.Entities;
using Meleh.Domain.Models;

namespace Meleh.Blazor.Services;

public class ApiProductService(HttpClient http) : IProductService<Building>
{
    public IEnumerable<Building> Products { get; private set; } = [];
    public int CurrentPage { get; private set; } = 1;
    public int TotalPages { get; private set; } = 1;
    public string? ErrorMessage { get; private set; }
    public event Action? ListChanged;

    public async Task GetProducts(int pageNo = 1, int pageSize = 3)
    {
        try
        {
            var query = QueryString.Create(new Dictionary<string, string?>
            {
                ["pageNo"] = pageNo.ToString(),
                ["pageSize"] = pageSize.ToString()
            });
            using var response = await http.GetAsync(http.BaseAddress!.AbsoluteUri + query.Value);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<ResponseData<ListModel<Building>>>();
            if (result is not { Success: true, Data: not null })
            {
                Reset(result?.ErrorMessage ?? "API вернул пустой ответ.");
            }
            else
            {
                Products = result.Data.Items;
                CurrentPage = result.Data.CurrentPage;
                TotalPages = Math.Max(1, result.Data.TotalPages);
                ErrorMessage = null;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Reset("Ошибка чтения API. Проверьте запуск Meleh.API и адрес ApiUrl в appsettings.json.");
        }

        // Список и Pager получают один экземпляр сервиса через CascadingValue.
        ListChanged?.Invoke();
    }

    private void Reset(string message)
    {
        Products = [];
        CurrentPage = TotalPages = 1;
        ErrorMessage = message;
    }
}
