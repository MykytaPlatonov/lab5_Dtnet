namespace CourseSystem.Models
{
    public class EFInstructorRepository : IInstructorRepository
    {
        private CourseDbContext context;

        public EFInstructorRepository(CourseDbContext ctx)
        {
            context = ctx;
        }

        public IQueryable<Instructor> Instructors => context.Instructors;

        public void CreateInstructor(Instructor instructor)
        {
            context.Add(instructor);
            context.SaveChanges();
        }

        public void DeleteInstructor(Instructor instructor)
        {
            context.Remove(instructor);
            context.SaveChanges();
        }

        public void SaveInstructor(Instructor instructor)
        {
            context.SaveChanges();
        }

        public Instructor? GetInstructorById(long id)
        {
            return context.Instructors.FirstOrDefault(i => i.InstructorID == id);
        }
    }
}