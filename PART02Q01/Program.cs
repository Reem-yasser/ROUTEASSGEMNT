using PART02Q01;
using System.Drawing;

//Question 01:
//Define an interface named IShape with a property Area and a method DisplayShapeInfo.
//Create two interfaces, ICircle and IRectangle, that inherit from IShape. Implement these interfaces
//in classes Circle and Rectangle. Test your implementation by creating instances of both classes and
//displaying their shape information.

namespace PART02Q01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle circle = new Circle { Radius = 5 };
            circle.DisplayShapeInfo();

            Rectangle rectangle = new Rectangle { Width = 4, Height = 6 };
            rectangle.DisplayShapeInfo();
        }
    }
}
