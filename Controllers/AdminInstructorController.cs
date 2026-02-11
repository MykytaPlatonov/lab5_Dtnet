using Microsoft.AspNetCore.Mvc;
using CourseSystem.Models;

namespace CourseSystem.Controllers
{
    public class AdminInstructorController : Controller
    {
        private IInstructorRepository repository;

        public AdminInstructorController(IInstructorRepository repo)
        {
            repository = repo;
        }

        // READ: Список всіх викладачів
        public ViewResult Index() => View(repository.Instructors);

        // CREATE: Форма для створення
        public ViewResult Create() => View("Edit", new Instructor());

        // CREATE/UPDATE: Збереження
        [HttpPost]
        public IActionResult Edit(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                if (instructor.InstructorID == 0)
                {
                    repository.CreateInstructor(instructor);
                }
                else
                {
                    repository.SaveInstructor(instructor);
                }
                TempData["message"] = $"{instructor.FirstName} {instructor.LastName} has been saved";
                return RedirectToAction("Index");
            }
            else
            {
                return View(instructor);
            }
        }

        // UPDATE: Форма для редагування
        public ViewResult Edit(long id)
        {
            var instructor = repository.Instructors
                .FirstOrDefault(i => i.InstructorID == id);
            return View(instructor);
        }

        // DELETE: Підтвердження видалення
        public ViewResult Delete(long id)
        {
            var instructor = repository.Instructors
                .FirstOrDefault(i => i.InstructorID == id);
            return View(instructor);
        }

        // DELETE: Видалення
        [HttpPost]
        public IActionResult Delete(Instructor instructor)
        {
            var instructorToDelete = repository.Instructors
                .FirstOrDefault(i => i.InstructorID == instructor.InstructorID);

            if (instructorToDelete != null)
            {
                repository.DeleteInstructor(instructorToDelete);
                TempData["message"] = $"{instructorToDelete.FirstName} {instructorToDelete.LastName} was deleted";
            }

            return RedirectToAction("Index");
        }

        // READ: Детальна інформація
        public ViewResult Details(long id)
        {
            var instructor = repository.Instructors
                .FirstOrDefault(i => i.InstructorID == id);
            return View(instructor);
        }
    }
}