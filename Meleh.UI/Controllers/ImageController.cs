using Meleh.UI.Data;
using Meleh.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Meleh.UI.Controllers
{
    public class ImageController(UserManager<ApplicationUser> userManager) : Controller
    {
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> GetAvatar()
        {
            var user = await userManager.GetUserAsync(User);
            if (user?.Avatar is { Length: > 0 } avatar)
            {
                var contentType = AvatarImage.GetContentType(avatar);
                if (contentType != null)
                    return File(avatar, contentType);
            }

            return File("~/images/no_photo.jpg", "image/jpeg");
        }
    }
}
