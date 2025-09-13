using Microsoft.AspNetCore.Identity;

namespace AuthenticationAndAuthorization.Models
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsRealCustomer { get; set; } // Boolean type property

    }
}
