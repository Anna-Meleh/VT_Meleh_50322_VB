namespace Meleh.Blazor.Services;

public interface IProductService<T> where T : class
{
    event Action? ListChanged;
    IEnumerable<T> Products { get; }
    int CurrentPage { get; }
    int TotalPages { get; }
    string? ErrorMessage { get; }
    Task GetProducts(int pageNo = 1, int pageSize = 3);
}
