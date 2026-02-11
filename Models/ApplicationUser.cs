using Microsoft.AspNetCore.Identity;

namespace CourseSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        public string FirstName { get; set; } = string.Empty;

        [PersonalData]
        public string LastName { get; set; } = string.Empty;

        [PersonalData]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public string? ProfilePicture { get; set; }

        public string? Bio { get; set; }
    }
}