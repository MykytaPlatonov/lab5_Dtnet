using Microsoft.EntityFrameworkCore;

namespace CourseSystem.Models
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetRequiredService<CourseDbContext>();

                if (context.Database.GetPendingMigrations().Any())
                {
                    context.Database.Migrate();
                }

                // Додаємо інструкторів, якщо їх немає
                if (!context.Instructors.Any())
                {
                    context.Instructors.AddRange(
                        new Instructor
                        {
                            FirstName = "Іван",
                            LastName = "Петренко",
                            Email = "ivan.petrenko@university.edu",
                            Phone = "+380501234567",
                            Specialization = "Web Development",
                            Bio = "Senior web developer with 10+ years of experience",
                            YearsOfExperience = 12
                        },
                        new Instructor
                        {
                            FirstName = "Марія",
                            LastName = "Коваленко",
                            Email = "maria.kovalenko@university.edu",
                            Phone = "+380502345678",
                            Specialization = "Database Management",
                            Bio = "Database architect and SQL expert",
                            YearsOfExperience = 8
                        },
                        new Instructor
                        {
                            FirstName = "Олексій",
                            LastName = "Сидоренко",
                            Email = "oleksiy.sydorenko@university.edu",
                            Phone = "+380503456789",
                            Specialization = "Programming Fundamentals",
                            Bio = "Passionate about teaching programming basics",
                            YearsOfExperience = 6
                        }
                    );

                    context.SaveChanges();
                }

                // Додаємо курси, якщо їх немає
                if (!context.Courses.Any())
                {
                    var instructors = context.Instructors.ToList();

                    context.Courses.AddRange(
                        new Course
                        {
                            Name = "ASP.NET Core MVC",
                            Description = "Основи створення веб-додатків на ASP.NET Core",
                            Price = 2999,
                            Category = "Web Development",
                            DurationHours = 40,
                            Level = "Intermediate",
                            InstructorID = instructors[0].InstructorID,
                            StartDate = DateTime.Now.AddDays(30),
                            MaxStudents = 25
                        },
                        new Course
                        {
                            Name = "Entity Framework Core",
                            Description = "Робота з базами даних у .NET",
                            Price = 2499,
                            Category = "Database",
                            DurationHours = 30,
                            Level = "Intermediate",
                            InstructorID = instructors[1].InstructorID,
                            StartDate = DateTime.Now.AddDays(45),
                            MaxStudents = 20
                        },
                        new Course
                        {
                            Name = "C# для початківців",
                            Description = "Основи мови програмування C#",
                            Price = 1999,
                            Category = "Programming",
                            DurationHours = 50,
                            Level = "Beginner",
                            InstructorID = instructors[2].InstructorID,
                            StartDate = DateTime.Now.AddDays(15),
                            MaxStudents = 30
                        }
                    );

                    context.SaveChanges();
                }
            }
        }
    }
}