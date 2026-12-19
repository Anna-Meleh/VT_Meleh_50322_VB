using Meleh.Domain.Entities;
using Meleh.Domain.Models;
using Xunit;

namespace Meleh.Tests;

public class CartTests
{
    [Fact]
    public void RepeatedBuildingIncrementsQuantityInsteadOfAddingAnotherRow()
    {
        var cart = new Cart();
        var house = new Building { Id = 1, Price = 100.25m };
        cart.AddToCart(house);
        cart.AddToCart(house);
        Assert.Single(cart.CartItems);
        Assert.Equal(2, cart.CartItems[1].Qty);
        Assert.Equal(2, cart.Count);
        Assert.Equal(200.50m, cart.TotalPrice);
    }

    [Fact]
    public void RemovingBuildingRemovesItsWholeQuantityAndRecalculatesTotal()
    {
        var cart = new Cart();
        var house = new Building { Id = 1, Price = 100.25m };
        cart.AddToCart(house); cart.AddToCart(house);
        cart.AddToCart(new Building { Id = 2, Price = 50.75m });
        cart.RemoveItems(1);
        Assert.Single(cart.CartItems);
        Assert.Equal(1, cart.Count);
        Assert.Equal(50.75m, cart.TotalPrice);
        cart.RemoveItems(999); // Отсутствующий объект не влияет на существующие строки.
        Assert.Equal(50.75m, cart.TotalPrice);
    }

    [Fact]
    public void ClearResetsItemsCountAndTotal()
    {
        var cart = new Cart();
        cart.AddToCart(new Building { Id = 1, Price = 10m });
        cart.ClearAll();
        Assert.Empty(cart.CartItems);
        Assert.Equal(0, cart.Count);
        Assert.Equal(0m, cart.TotalPrice);
    }
}
