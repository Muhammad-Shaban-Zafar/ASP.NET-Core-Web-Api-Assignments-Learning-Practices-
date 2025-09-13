using Microsoft.AspNetCore.Identity;

namespace MyWebApi.Domain
{
    public class ApplicationUser : IdentityUser
    {
        // Custom properties
        public string FullName { get; set; }

        // Navigation property for one-to-one relationship with Student
        // Student se one-to-one relation
        public Student? Student { get; set; }
    }
}
