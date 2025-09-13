namespace AuthenticationAndAuthorization.Models
{
    public class UserProfile
    {
        // Id as Primary Key
        public int UserProfileId { get; set; }

        // User Id ke liye Foreign Key
        // Yeh AspNetUsers table ke Id se link hoga
        public string UserId { get; set; }

        // Navigation property for one-to-one relationship
        public virtual ApplicationUser User { get; set; }

        // Custom profile properties
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        // ... mazeed properties
    }
}
