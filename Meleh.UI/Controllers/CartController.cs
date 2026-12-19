using Meleh.Domain.Models;
using Meleh.UI.Extensions;
using Meleh.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.Controllers;

public class CartController(IProductService productService) : Controller
{
    public IActionResult Index()
    {
        var cart = HttpContext.Session.Get<Cart>("cart");
        return View(cart);
    }

    [HttpGet("[controller]/add/{id:int}")]
    public async Task<IActionResult> Add(int id, string? returnUrl)
    {
        var response = await productService.GetProductByIdAsync(id);
        if (!response.Success)
            return NotFound(response.ErrorMessage ?? "Постройка не найдена.");
        var cart = HttpContext.Session.Get<Cart>("cart");
        cart.AddToCart(response.Data);
        HttpContext.Session.Set("cart", cart);
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/Catalog");
    }

    [HttpGet("[controller]/remove/{id:int}")]
    public IActionResult Remove(int id)
    {
        var cart = HttpContext.Session.Get<Cart>("cart");
        cart.RemoveItems(id);
        HttpContext.Session.Set("cart", cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        var cart = HttpContext.Session.Get<Cart>("cart");
        cart.ClearAll();
        HttpContext.Session.Set("cart", cart);
        return RedirectToAction(nameof(Index));
    }
}
