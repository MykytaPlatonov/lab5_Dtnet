using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace CourseSystem.Models
{
    public class SessionCart : Cart
    {
        private ISession? _session;

        public static Cart GetCart(HttpContext context)
        {
            var cart = new SessionCart();
            cart._session = context.Session;

            // Завантажуємо збережений кошик з сесії
            var cartData = context.Session.GetString("CourseCart");
            if (!string.IsNullOrEmpty(cartData))
            {
                var savedCart = JsonSerializer.Deserialize<List<CartLine>>(cartData);
                if (savedCart != null)
                {
                    foreach (var line in savedCart)
                    {
                        for (int i = 0; i < line.Quantity; i++)
                        {
                            cart.AddItem(line.Course);
                        }
                    }
                }
            }

            return cart;
        }

        public override void AddItem(Course course, int quantity = 1)
        {
            base.AddItem(course, quantity);
            SaveCart();
        }

        public override void RemoveLine(Course course)
        {
            base.RemoveLine(course);
            SaveCart();
        }

        public override void Clear()
        {
            base.Clear();
            _session?.Remove("CourseCart");
        }

        private void SaveCart()
        {
            if (_session != null)
            {
                _session.SetString("CourseCart",
                    JsonSerializer.Serialize(this.Lines.ToList()));
            }
        }
    }
}