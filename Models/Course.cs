using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseSystem.Models
{
    public class Course
    {
        public long? CourseID { get; set; }

        [Required(ErrorMessage = "Please enter course name")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Course name must be between 3 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter course description")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter course price")]
        [Range(0.01, 100000, ErrorMessage = "Price must be between 0.01 and 100,000")]
        [Column(TypeName = "decimal(8, 2)")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Please select category")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter course duration")]
        [Range(1, 200, ErrorMessage = "Duration must be between 1 and 200 hours")]
        [Display(Name = "Duration (hours)")]
        public int DurationHours { get; set; }

        [Required(ErrorMessage = "Please select difficulty level")]
        [Display(Name = "Difficulty Level")]
        public string Level { get; set; } = "Beginner";

        [Display(Name = "Instructor")]
        public long? InstructorID { get; set; }

        [ForeignKey("InstructorID")]
        public Instructor? Instructor { get; set; }

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Maximum Students")]
        [Range(1, 100, ErrorMessage = "Maximum students must be between 1 and 100")]
        public int MaxStudents { get; set; } = 30;
    }
}