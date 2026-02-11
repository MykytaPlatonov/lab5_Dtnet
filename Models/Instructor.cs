using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseSystem.Models
{
    public class Instructor
    {
        public long? InstructorID { get; set; }

        [Required(ErrorMessage = "Please enter instructor's first name")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter instructor's last name")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter email address")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter phone number")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter specialization")]
        public string Specialization { get; set; } = string.Empty;

        public string Bio { get; set; } = string.Empty;

        [Range(1, 50, ErrorMessage = "Experience must be between 1 and 50 years")]
        [Display(Name = "Years of Experience")]
        public int YearsOfExperience { get; set; }

        // Navigation property - один викладач може вести багато курсів
        public ICollection<Course> Courses { get; set; } = new List<Course>();

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}