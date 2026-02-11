using System.Text.Json;

namespace CourseSystem.Models
{
    public class Cart
    {
        private readonly List<CartLine> lineCollection = new();

        public virtual void AddItem(Course course, int quantity = 1)
        {
            var line = lineCollection
                .FirstOrDefault(c => c.Course.CourseID == course.CourseID);

            if (line == null)
            {
                lineCollection.Add(new CartLine
                {
                    Course = course,
                    Quantity = quantity
                });
            }
            else
            {
                line.Quantity += quantity;
            }
        }

        public virtual void RemoveLine(Course course)
        {
            lineCollection.RemoveAll(l => l.Course.CourseID == course.CourseID);
        }

        public virtual void Clear()
        {
            lineCollection.Clear();
        }

        public virtual IEnumerable<CartLine> Lines => lineCollection;

        public virtual decimal ComputeTotalValue()
        {
            return lineCollection.Sum(e => e.Course.Price * e.Quantity);
        }

        public virtual int TotalCourses => lineCollection.Sum(e => e.Quantity);
    }

    public class CartLine
    {
        public int CartLineID { get; set; }
        public Course Course { get; set; } = new();
        public int Quantity { get; set; }
    }
}