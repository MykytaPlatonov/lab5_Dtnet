using Microsoft.EntityFrameworkCore;

namespace CourseSystem.Models
{
    public class CourseDbContext : DbContext
    {
        public CourseDbContext(DbContextOptions<CourseDbContext> options)
            : base(options) { }

        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Instructor> Instructors => Set<Instructor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Налаштування зв'язку один-до-багатьох
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorID)
                .OnDelete(DeleteBehavior.SetNull); // При видаленні інструктора, курс залишається з NULL

            base.OnModelCreating(modelBuilder);
        }
    }
}