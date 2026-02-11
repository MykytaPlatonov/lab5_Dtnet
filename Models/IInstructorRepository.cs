namespace CourseSystem.Models
{
    public interface IInstructorRepository
    {
        IQueryable<Instructor> Instructors { get; }
        void CreateInstructor(Instructor instructor);
        void DeleteInstructor(Instructor instructor);
        void SaveInstructor(Instructor instructor);
        Instructor? GetInstructorById(long id);
    }
}