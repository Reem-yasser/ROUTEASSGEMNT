namespace ASSIGMENT06
{
    internal class Program
    {
        // Q2
        //class Person
        //{
        //    public String Name ;
        //}

        //static void RefByValue(Person p)
        //{
        //    p.Name = "Ali";
        //    p = new Person();
        //    p.Name = "Ahmed";
        //}

        //// دالة تمرير بالـ Reference
        //static void RefByReference(ref Person p)
        //{
        //    p = new Person();
        //    p.Name = "Mona";
        //}

        static void Main(string[] args)
        {
            #region Q1

            //// Pass by Value
            //void PassByValue(int x)
            //{
            //    x = x + 10;
            //    Console.WriteLine("Inside PassByValue: " + x);
            //}

            //// Pass by Reference
            //void PassByReference(ref int x)
            //{
            //    x = x + 10;
            //    Console.WriteLine("Inside PassByReference: " + x);
            //}

            //int num = 5;
            //PassByValue(num);
            //Console.WriteLine("After PassByValue: " + num); // Output: 5

            //PassByReference(ref num);
            //Console.WriteLine("After PassByReference: " + num); // Output: 15

            #endregion

            #region Q2

            //Person per = new Person();
            //per.Name = "Reem";

            //RefByValue(per);
            //Console.WriteLine("After RefByValue: " + per.Name); 

            //RefByReference(ref per);
            //Console.WriteLine("After RefByReference: " + per.Name);
            #endregion

            #region Q3

            //(int sum, int diff) Calc(int a, int b, int c, int d)
            //{
            //    int sumResult = a + b;
            //    int subResult = c - d;
            //    return (sumResult, subResult);
            //}

            //// الاستخدام:
            //Console.Write("Enter 4 numbers: ");
            //int x = int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());
            //int z = int.Parse(Console.ReadLine());
            //int w = int.Parse(Console.ReadLine());

            //var result = Calc(x, y, z, w);
            //Console.WriteLine("Sum = " + result.sum);
            //Console.WriteLine("Subtraction = " + result.diff);


            #endregion

            #region Q4
            //int SumDigits(int number)
            //{
            //    int sum = 0;
            //    while (number != 0)
            //    {
            //        sum += number % 10;
            //        number /= 10;
            //    }
            //    return sum;
            //}

            //Console.Write("Enter a number: ");
            //int num = int.Parse(Console.ReadLine());
            //int result = SumDigits(num);
            //Console.WriteLine($"The sum of the digits of the number {num} is: {result}");

            #endregion

            #region Q5
            //bool IsPrime(int n)
            //{
            //    if (n <= 1) return false;
            //    for (int i = 2; i <= Math.Sqrt(n); i++)
            //    {
            //        if (n % i == 0) return false;
            //    }
            //    return true;
            //}


            //Console.Write("Enter number: ");
            //int check = int.Parse(Console.ReadLine());
            //Console.WriteLine("Is prime? " + IsPrime(check));

            #endregion

            #region Q6
            //void MinMaxArray(int[] arr, ref int min, ref int max)
            //{
            //    min = arr[0];
            //    max = arr[0];
            //    foreach (int n in arr)
            //    {
            //        if (n < min) min = n;
            //        if (n > max) max = n;
            //    }
            //}

            //int[] nums = { 4, 2, 9, 1, 5 };
            //int min = 0, max = 0;
            //MinMaxArray(nums, ref min, ref max);
            //Console.WriteLine("Min = " + min);
            //Console.WriteLine("Max = " + max);

            #endregion

            #region Q7
            //long Factorial(int n)
            //{
            //    long result = 1;
            //    for (int i = 2; i <= n; i++)
            //    {
            //        result *= i;
            //    }
            //    return result;
            //}

            //Console.Write("Enter number: ");
            //int val = int.Parse(Console.ReadLine());
            //Console.WriteLine("Factorial = " + Factorial(val));

            #endregion

            #region Q8
            //string ChangeChar(string text, int index, char newChar)
            //{
            //    if (index < 0 || index >= text.Length)
            //        return text;

            //    char[] chars = text.ToCharArray();
            //    chars[index] = newChar;
            //    return new string(chars);
            //}

            //// الاستخدام
            //Console.Write("Enter text: ");
            //string str = Console.ReadLine();
            //Console.Write("Enter position (0-based): ");
            //int pos = int.Parse(Console.ReadLine());
            //Console.Write("Enter new character: ");
            //char ch = char.Parse(Console.ReadLine());

            //string newText = ChangeChar(str, pos, ch);
            //Console.WriteLine("New text: " + newText);

            #endregion


        }
    }
}
