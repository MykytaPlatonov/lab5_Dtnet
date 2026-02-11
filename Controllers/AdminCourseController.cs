using Microsoft.AspNetCore.Mvc;
using CourseSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseSystem.Controllers
{
    public class AdminCourseController : Controller
    {
        private ICourseRepository courseRepository;
        private IInstructorRepository instructorRepository;

        public AdminCourseController(ICourseRepository courseRepo, IInstructorRepository instructorRepo)
        {
            courseRepository = courseRepo;
            instructorRepository = instructorRepo;
        }

        // READ: Список всіх курсів
        public ViewResult Index() => View(courseRepository.Courses);

        // Допоміжний метод для списку інструкторів
        private void PopulateInstructorsDropdown()
        {
            ViewBag.Instructors = instructorRepository.Instructors
                .Select(i => new SelectListItem
                {
                    Value = i.InstructorID.ToString(),
                    Text = i.FullName
                });
        }

        // CREATE: Форма для створення
        public ViewResult Create()
        {
            PopulateInstructorsDropdown();
            return View("Edit", new Course());
        }

        // CREATE/UPDATE: Збереження
        [HttpPost]
        public IActionResult Edit(Course course)
        {
            if (ModelState.IsValid)
            {
                if (course.CourseID == 0)
                {
                    courseRepository.CreateCourse(course);
                }
                else
                {
                    courseRepository.SaveCourse(course);
                }
                TempData["message"] = $"{course.Name} has been saved";
                return RedirectToAction("Index");
            }
            else
            {
                PopulateInstructorsDropdown();
                return View(course);
            }
        }

        // UPDATE: Форма для редагування
        public ViewResult Edit(long id)
        {
            var course = courseRepository.Courses
                .FirstOrDefault(c => c.CourseID == id);
            PopulateInstructorsDropdown();
            return View(course);
        }

        // DELETE: Підтвердження видалення
        public ViewResult Delete(long id)
        {
            var course = courseRepository.Courses
                .FirstOrDefault(c => c.CourseID == id);
            return View(course);
        }

        // DELETE: Видалення
        [HttpPost]
        public IActionResult Delete(Course course)
        {
            var courseToDelete = courseRepository.Courses
                .FirstOrDefault(c => c.CourseID == course.CourseID);

            if (courseToDelete != null)
            {
                courseRepository.DeleteCourse(courseToDelete);
                TempData["message"] = $"{courseToDelete.Name} was deleted";
            }

            return RedirectToAction("Index");
        }

        // READ: Детальна інформація
        public ViewResult Details(long id)
        {
            var course = courseRepository.Courses
                .FirstOrDefault(c => c.CourseID == id);
            return View(course);
        }
    }
}