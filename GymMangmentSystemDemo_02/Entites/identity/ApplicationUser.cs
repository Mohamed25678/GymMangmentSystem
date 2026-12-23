using Microsoft.AspNetCore.Identity;

namespace GymMangmentSystemDemo_02.Entites.identity
{
    public class ApplicationUser:IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;

    }
}
