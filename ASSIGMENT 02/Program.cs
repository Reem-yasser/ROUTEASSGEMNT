using System.Xml.Linq;

namespace ASSIGMENT_02
{
    internal class Program
    {
        //class Person //Q6
        //{
        //    public string Namee;
        //}
        static void Main(string[] args)
        {
            #region Q1
            //Console.Write("Enter a number: ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("You entered: " + number);
            #endregion

            #region Q2
            //string input = "REEM";
            //int result = Convert.ToInt32(input); 
            //Console.WriteLine("Converted number: " + result);

            //🛑 What will happen:
            //System.FormatException will be thrown because the string contains
            //non - numeric characters(abc), and Convert.ToInt32 expects a purely
            //numeric string.
            #endregion

            #region Q3
            //float a = 10.5f;
            //float b = 5.5f;


            //Console.WriteLine($"Sum = {a + b}"); //sum = 16
            //Console.WriteLine($"Subtract = {a - b}");//subtract = 5 
            //Console.WriteLine($"Multiply = {a * b}");//Multiply = 57.75
            //Console.WriteLine($"Division = {a / b}"); //Division = 1.90
            #endregion

            #region Q4
            //string message = "Reem Yasser";
            //string sub = message.Substring(5, 6);
            //Console.WriteLine("Substring: " + sub);
            #endregion

            #region Q5
            //int x = 8;
            //int y = x; // y=8 
            //x = 100;
            //Console.WriteLine($"x= {x} , y= {y}"); //x= 100 , y= 8 
            #endregion

            #region Q6
            //Person p1 = new Person();
            //p1.Namee = "reem";

            //Person p2 = p1; // Reference copied
            //p2.Namee = "yasser";

            //Console.WriteLine("p1.Name: " + p1.Namee);
            //Console.WriteLine("p2.Name: " + p2.Namee);
            ////Both p1.Namee and p2.Namee will show Yasser because both variables point to the same object.
            #endregion

            #region Q7
            //String str1 = "REEM";
            //String str2 = " YASSER";
            //String str3 = string.Concat(str1, str2);
            //Console.WriteLine(str3);  //REEM YASSER
            #endregion

            #region Q8
            //int d;
            //d = Convert.ToInt32(!(30 < 20)); // ANSWER B.A value 1 will be assigned to d.
            #endregion

            #region Q9
            //Console.WriteLine(13 / 2 + " " + 13 % 2); // Answer -> d) 6 1
            #endregion

            #region Q10
            //int num = 1, z = 5;


            //if (!(num <= 0))
            //    Console.WriteLine(++num + z++ + " " + ++z);
            //else
            //    Console.WriteLine(--num + z-- + " " + --z);       
            ////Answer -> d) 7 7

            #endregion




        }
    }
    
}
