namespace ASSGIMENT04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q6
            //Console.WriteLine("ENTER A NUMBER");
            //int N = int.Parse(Console.ReadLine());
            //for (int i = 1; i <=N; i++) 
            //    Console.WriteLine(i);
            #endregion

            #region Q7
            //Console.WriteLine("ENTER A NUMBER");
            //int N = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 12; i++)
            //    Console.WriteLine(N * i + " ");
            #endregion

            #region Q8
            //Console.WriteLine("ENTER A NUMBER");
            //int N = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= N; i+=2) 
            //    Console.WriteLine(i + " ");
            #endregion

            #region Q9
            //Console.WriteLine("enter the base:");
            //int b = int.Parse(Console.ReadLine());
            //Console.WriteLine("ENTER THE POWER");
            //int e = int.Parse(Console.ReadLine());
            //int result = 1;
            //for (int i = 0; i < e; i++) 
            //    result *= b;
            //Console.WriteLine(" the result " + result);
            #endregion

            #region Q10
            //int[] marks = new int[5];
            //int total = 0;

            //Console.WriteLine("Enter marks of five subjects:");
            //for (int i = 0; i < 5; i++)
            //{
            //    marks[i] = int.Parse(Console.ReadLine());
            //    total += marks[i];
            //}

            //int average = total / 5;
            //int percentage =(int) ((total / 500.0) * 100);

            //Console.WriteLine("Total marks = " + total);
            //Console.WriteLine("Average marks = " + average);
            //Console.WriteLine("Percentage = " + percentage);
            #endregion

            #region Q11
            //Console.Write("Enter month number (1-12): ");
            //int month = int.Parse(Console.ReadLine());

            //int days = 0;
            //switch (month)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        days = 31;
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        days = 30;
            //        break;
            //    case 2:
            //        days = 28; // Or 29 in leap year
            //        break;
            //    default:
            //        Console.WriteLine("Invalid month number");
            //        return;
            //}

            //Console.WriteLine("Days in Month: " + days);

            #endregion

            #region Q12
            //Console.Write("Enter first number: ");
            //double num1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter operator (+, -, *, /): ");
            //char op = char.Parse(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //double num2 = double.Parse(Console.ReadLine());

            //double result = 0;

            //switch (op)
            //{
            //    case '+': result = num1 + num2; break;
            //    case '-': result = num1 - num2; break;
            //    case '*': result = num1 * num2; break;
            //    case '/':
            //        if (num2 != 0) result = num1 / num2;
            //        else { Console.WriteLine("Cannot divide by zero."); return; }
            //        break;
            //    default: Console.WriteLine("Invalid operator"); return;
            //}

            //Console.WriteLine("Result: " + result);

            #endregion

            #region Q13
            //Console.Write("Enter a string: ");
            //string input = Console.ReadLine();
            //string reversed = "";
            //for (int i = input.Length - 1; i >= 0; i--)
            //    reversed += input[i];
            //Console.WriteLine("Reversed: " + reversed);

            #endregion

            #region Q14
            //Console.Write("Enter an integer: ");
            //int num = int.Parse(Console.ReadLine());
            //int rev = 0;

            //while (num != 0)
            //{
            //    rev = rev * 10 + num % 10;
            //    num /= 10;
            //}

            //Console.WriteLine("Reversed number: " + rev);

            #endregion

            #region Q15
            //    Console.Write("Input starting number of range: ");
            //    int start = int.Parse(Console.ReadLine());

            //    Console.Write("Input ending number of range: ");
            //    int end = int.Parse(Console.ReadLine());

            //    Console.WriteLine("The prime numbers between {0} and {1} are:", start, end);

            //    for (int i = start; i <= end; i++)
            //    {
            //        if (IsPrime(i))
            //        {
            //            Console.Write(i + " ");
            //        }
            //    }
            //    Console.WriteLine();
            //}

            //static bool IsPrime(int n)
            //{
            //    if (n <= 1) return false;
            //    for (int i = 2; i <= Math.Sqrt(n); i++)
            //    {
            //        if (n % i == 0) return false;
            //    }
            //    return true;

            #endregion

            #region Q17
            //Console.WriteLine("Enter coordinates for three points:");

            //Console.Write("x1: ");
            //double x1 = double.Parse(Console.ReadLine());
            //Console.Write("y1: ");
            //double y1 = double.Parse(Console.ReadLine());

            //Console.Write("x2: ");
            //double x2 = double.Parse(Console.ReadLine());
            //Console.Write("y2: ");
            //double y2 = double.Parse(Console.ReadLine());

            //Console.Write("x3: ");
            //double x3 = double.Parse(Console.ReadLine());
            //Console.Write("y3: ");
            //double y3 = double.Parse(Console.ReadLine());

            //// حساب مساحة المثلث
            //double area = 0.5 * (x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2));

            //// التحقق من كونها صفر (مع اعتبار الدقة)
            //if (Math.Abs(area) < 0.000001)
            //    Console.WriteLine("The points lie on the same straight line.");
            //else
            //    Console.WriteLine("The points do NOT lie on the same straight line.");
            #endregion

            #region Q18
            //Console.Write("Enter the time taken to complete the task (in hours): ");
            //double hours = double.Parse(Console.ReadLine());

            //if (hours >= 2 && hours < 3)
            //{
            //    Console.WriteLine("Highly efficient.");
            //}
            //else if (hours >= 3 && hours < 4)
            //{
            //    Console.WriteLine("Improve your speed.");
            //}
            //else if (hours >= 4 && hours <= 5)
            //{
            //    Console.WriteLine("You need training to improve your speed.");
            //}
            //else if (hours > 5)
            //{
            //    Console.WriteLine("You must leave the company.");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Time should be at least 2 hours.");
            //}
            #endregion

        }
    }
}
