using Meleh.Domain.Entities;

namespace Meleh.Domain.Models;

public class CartItem
{
    public Building Item { get; set; } = new();
    public int Qty { get; set; }
}
