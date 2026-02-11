namespace CourseSystem.Models
{
    public interface ICourseRepository
    {
        IQueryable<Course> Courses { get; }
        void CreateCourse(Course course);
        void DeleteCourse(Course course);
        void SaveCourse(Course course);
        Course? GetCourseById(long id);
    }
}