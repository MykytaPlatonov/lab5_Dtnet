using Microsoft.AspNetCore.Mvc;
using CourseSystem.Models;

namespace CourseSystem.Controllers
{
    public class CartController : Controller
    {
        private ICourseRepository repository;

        public CartController(ICourseRepository repo)
        {
            repository = repo;
        }

        private Cart GetCart()
        {
            return SessionCart.GetCart(HttpContext);
        }

        // Перегляд кошика
        public ViewResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // Додати курс до кошика
        public RedirectToActionResult AddToCart(long courseId)
        {
            var course = repository.Courses
                .FirstOrDefault(c => c.CourseID == courseId);

            if (course != null)
            {
                var cart = GetCart();
                cart.AddItem(course, 1);
            }

            return RedirectToAction("Index", "Home");
        }

        // Видалити курс з кошика
        public RedirectToActionResult RemoveFromCart(long courseId)
        {
            var course = repository.Courses
                .FirstOrDefault(c => c.CourseID == courseId);

            if (course != null)
            {
                var cart = GetCart();
                cart.RemoveLine(course);
            }

            return RedirectToAction("Index");
        }

        // Очистити кошик
        public RedirectToActionResult ClearCart()
        {
            var cart = GetCart();
            cart.Clear();
            return RedirectToAction("Index");
        }
    }
}