using Meleh.Domain.Entities;
using System.Text.Json.Serialization;

namespace Meleh.Domain.Models;

public class Cart
{
    public Dictionary<int, CartItem> CartItems { get; set; } = new();

    public virtual void AddToCart(Building building)
    {
        if (CartItems.TryGetValue(building.Id, out var item)) item.Qty++;
        else CartItems.Add(building.Id, new CartItem { Item = building, Qty = 1 });
    }

    public virtual void RemoveItems(int id) => CartItems.Remove(id);
    public virtual void ClearAll() => CartItems.Clear();

    [JsonIgnore]
    public int Count => CartItems.Sum(pair => pair.Value.Qty);
    [JsonIgnore]
    public decimal TotalPrice => CartItems.Sum(pair => pair.Value.Item.Price * pair.Value.Qty);
}
