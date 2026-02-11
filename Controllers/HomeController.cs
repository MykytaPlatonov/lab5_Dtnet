using Microsoft.AspNetCore.Mvc;
using CourseSystem.Models;
using CourseSystem.Models.ViewModels;

namespace CourseSystem.Controllers
{
    public class HomeController : Controller
    {
        private ICourseRepository repository;
        public int PageSize = 6;

        public HomeController(ICourseRepository repo)
        {
            repository = repo;
        }
        public IActionResult Instructors()
        {
            var instructors = repository.Courses
                .Select(c => c.Instructor)
                .Distinct()
                .Where(i => i != null);

            return View(instructors);
        }
        public IActionResult Index(string category = null, int page = 1)
        {
            IQueryable<Course> coursesQuery = repository.Courses;

            if (!string.IsNullOrEmpty(category))
            {
                coursesQuery = coursesQuery.Where(c => c.Category == category);
            }

            var courses = coursesQuery
                .OrderBy(c => c.CourseID)
                .Skip((page - 1) * PageSize)
                .Take(PageSize);

            var pagingInfo = new PagingInfo
            {
                CurrentPage = page,
                ItemsPerPage = PageSize,
                TotalItems = coursesQuery.Count()
            };

            var viewModel = new CourseListViewModel
            {
                Courses = courses,
                PagingInfo = pagingInfo,
                CurrentCategory = category
            };

            return View(viewModel);
        }
    }
}