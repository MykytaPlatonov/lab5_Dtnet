using CourseSystem.Models;

namespace CourseSystem.Models.ViewModels
{
    public class CourseListViewModel
    {
        public IEnumerable<Course> Courses { get; set; } = Enumerable.Empty<Course>();
        public PagingInfo PagingInfo { get; set; } = new();
        public string? CurrentCategory { get; set; } // Додано для категорії
    }
}