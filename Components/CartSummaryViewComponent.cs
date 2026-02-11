using Microsoft.AspNetCore.Mvc;
using CourseSystem.Models;

namespace CourseSystem.Components
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = SessionCart.GetCart(HttpContext);
            return View(cart);
        }
    }
}