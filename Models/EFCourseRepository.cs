using Microsoft.EntityFrameworkCore; // дндюире же
using System.Linq;

namespace CourseSystem.Models
{
    public class EFCourseRepository : ICourseRepository
    {
        private CourseDbContext context;

        public EFCourseRepository(CourseDbContext ctx)
        {
            context = ctx;
        }

        public IQueryable<Course> Courses => context.Courses.Include(c => c.Instructor);

        public void CreateCourse(Course course)
        {
            context.Add(course);
            context.SaveChanges();
        }

        public void DeleteCourse(Course course)
        {
            context.Remove(course);
            context.SaveChanges();
        }

        public void SaveCourse(Course course)
        {
            context.SaveChanges();
        }

        public Course? GetCourseById(long id)
        {
            return context.Courses
                .Include(c => c.Instructor)
                .FirstOrDefault(c => c.CourseID == id);
        }
    }
}