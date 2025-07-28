
namespace ASSIGMENT02
{
    internal class Program
    {
        //static double ReadDouble(string label)
        //{
        //    double value;
        //    while (true)
        //    {
        //        Console.Write($"Enter value for {label}: ");
        //        string input = Console.ReadLine();
        //        if (double.TryParse(input, out value))
        //            return value;
        //        else
        //            Console.WriteLine("Invalid input. Please enter a valid number.");
        //    }
        //}
        static void Main(string[] args)
        {
            #region project01
            #region Q3

            //Console.WriteLine("Enter the First Point (x, y, z)");
            //double x1 = ReadDouble("X1");
            //double y1 = ReadDouble("Y1");
            //double z1 = ReadDouble("Z1");

            //Point3D p1 = new Point3D(x1, y1, z1);

            //Console.WriteLine("Enter the Second Point (x, y, z)");
            //double x2 = ReadDouble("X2");
            //double y2 = ReadDouble("Y2");
            //double z2 = ReadDouble("Z2");

            //Point3D p2 = new Point3D(x2, y2, z2);
            //#endregion

            //#region Q4
            //if (p1 == p2) 
            //    Console.WriteLine(" They are Equal");
            //else
            //    Console.WriteLine("Not Equal");


            //#endregion

            //#region Q5

            //Point3D[] points =
            //{
            //     new Point3D(3, 2,1),
            //     new Point3D(1, 5,6),
            //     new Point3D(2, 1,3),
            //     new Point3D(3, 1,2),
            //     new Point3D(1, 2,3)
            // };

            //var sorted = points.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();

            //foreach (var p in sorted)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #endregion


            #region project02
            //try
            //{
            //    Console.WriteLine($"sum : {project02.Sum(2, 5)}");
            //    Console.WriteLine($"subtract : {project02.Subtract(2, 5)}");
            //    Console.WriteLine($"multiply : {project02.Multiply(2, 5)}");
            //    Console.WriteLine($"division : {project02.Division(2, 0)}");
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Unexpected error: {ex.Message}");
            //}

            #endregion

            #region project03
            Duration D1 = new Duration(1, 50, 35);
            Duration D2 = new Duration(5, 20, 25);

            Duration D3 = D1 + D2;
            Console.WriteLine(D3.ToString());

            D3 = D1 + 7800;
            Console.WriteLine(D3.ToString());

     
            D3 = 666 + D3;
            Console.WriteLine(D3.ToString());

            D3 = ++D1;
            Console.WriteLine(D3.ToString());

            D3 = --D1;
            Console.WriteLine(D3.ToString());

            D1 = D1-D2;
            Console.WriteLine(D1.ToString());


            #endregion

        }
    }
}
