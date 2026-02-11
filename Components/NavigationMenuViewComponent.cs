using Microsoft.AspNetCore.Mvc;
using CourseSystem.Models;

namespace CourseSystem.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private ICourseRepository repository;

        public NavigationMenuViewComponent(ICourseRepository repo)
        {
            repository = repo;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = RouteData?.Values["category"]?.ToString() ?? "";

            var categories = repository.Courses
                .Select(c => c.Category)
                .Distinct()
                .OrderBy(c => c);

            return View(categories);
        }
    }
}