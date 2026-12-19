using Meleh.Domain.Models;
using Meleh.UI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.ViewComponents;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View(HttpContext.Session.Get<Cart>("cart"));
}
