using Microsoft.AspNetCore.Identity;

namespace KatalogGier.Data
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsAdmin { get; set; } = false;
    }
}