using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
       public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
