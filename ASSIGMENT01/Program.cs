using System;
using System.Drawing;

namespace ASSIGMENT01
{

    internal class Program
    {
        static void Main(string[] args)
        {
            #region PART01
            #region Q01
            //Console.WriteLine("DAYS OF THE WEEK");
            //foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //    Console.WriteLine(day);
            #endregion

            #region Q02
            //PERSON[] people = new PERSON[3];

            //people[0] = new PERSON { Name = "Ali", Age = 30 };
            //people[1] = new PERSON { Name = "Sara", Age = 25 };
            //people[2] = new PERSON { Name = "Mona", Age = 35 };

            //foreach (var person in people)
            //{
            //    Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            //}
            #endregion

            #region Q03
            //Console.Write("Enter a season (Spring, Summer, Autumn, Winter): ");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Season season))
            //{
            //    switch (season)
            //    {
            //        case Season.Spring: Console.WriteLine("March to May"); break;
            //        case Season.Summer: Console.WriteLine("June to August"); break;
            //        case Season.Autumn: Console.WriteLine("September to November"); break;
            //        case Season.Winter: Console.WriteLine("December to February"); break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid season.");
            //}
            #endregion

            #region Q04

            //PERMISSIONS userPermissions = PERMISSIONS.Read | PERMISSIONS.Write;


            //userPermissions |= PERMISSIONS.Execute;


            //userPermissions &= ~PERMISSIONS.Write;


            //if ((userPermissions & PERMISSIONS.Read) == PERMISSIONS.Read)
            //    Console.WriteLine("Read permission exists.");

            //Console.WriteLine($"Current permissions: {userPermissions}");
            #endregion

            #region Q05
            //Console.Write("Enter a color: ");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Colors color))
            //{
            //    Console.WriteLine($"{color} is a primary color.");
            //}
            //else
            //{
            //    Console.WriteLine($"{input} is not a primary color.");
            //}
            #endregion

            #region Q06
            //    POINT P1 = new POINT();
            //    POINT P2=new POINT();

            //    Console.WriteLine("Enter first point:");
            //    P1.X = ReadDouble("X1");
            //    P1.Y = ReadDouble("Y1");

            //    Console.WriteLine("Enter second point:");
            //    P2.X = ReadDouble("X2");
            //    P2.Y = ReadDouble("Y2");

            //    double distance = Math.Sqrt(Math.Pow(P2.X - P1.X, 2) + Math.Pow(P2.Y - P1.Y, 2));
            //    Console.WriteLine($"Distance: {distance:F2}");
            //}

            //static double ReadDouble(string label)
            //{
            //    double value;
            //    while (true)
            //    {
            //        Console.Write($"Enter {label}: ");
            //        if (double.TryParse(Console.ReadLine(), out value))
            //        {
            //            break;
            //        }
            //        else
            //        {
            //            Console.WriteLine("❌ Invalid number. Please enter a numeric value.");
            //        }
            //    }
            //    return value;
            //}
            #endregion

            #region Q07
            //    PERSON[] people = new PERSON[3];

            //    for (int i = 0; i < 3; i++)
            //    {
            //        Console.Write($"Enter name for person {i + 1}: ");
            //        people[i].Name = Console.ReadLine();

            //        Console.Write($"Enter age for person {i + 1}: ");
            //        people[i].Age = int.Parse(Console.ReadLine());
            //    }

            //    PERSON oldest = people[0];

            //    foreach (var person in people)
            //    {
            //        if (person.Age > oldest.Age)
            //            oldest = person;
            //    }

            //    Console.WriteLine($"Oldest Person: {oldest.Name}, Age: {oldest.Age}");
            //}
            #endregion

            #endregion

        }
    }
}

