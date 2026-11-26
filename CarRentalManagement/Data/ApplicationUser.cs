using Microsoft.AspNetCore.Identity;

namespace CarRentalManagement.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
    }

}
