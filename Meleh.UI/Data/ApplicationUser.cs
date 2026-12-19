using Microsoft.AspNetCore.Identity;

namespace Meleh.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar { get; set; }

    }
}
