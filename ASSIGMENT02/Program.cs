using System.Collections;

namespace ASSIGMENT02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
            //Q01.ReverseArrayList(list);

            //foreach (var item in list)
            //    Console.Write(item + " ");  
            #endregion

            #region Q02
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            //List<int> evens = Q02.GetEvenNumbers(numbers);

            //Console.WriteLine(string.Join(" ", evens));

            #endregion

            #region Q03
            //FixedSizeList<int> list = new FixedSizeList<int>(3);
            //list.Add(10);
            //list.Add(20);
            //list.Add(30);

            //Console.WriteLine(list.Get(1)); 
            #endregion

            #region Q04
            //Console.Write("Enter array size and number of queries : ");
            //string[] input1 = Console.ReadLine().Split();
            //int n = int.Parse(input1[0]);
            //int q = int.Parse(input1[1]);


            //Console.WriteLine($"Enter {n} elements of the array : ");
            //int[] array = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            
            //for (int i = 0; i < q; i++)
            //{
            //    Console.Write($"Enter value X for query #{i + 1}: ");
            //    int x = int.Parse(Console.ReadLine());
            //    Console.WriteLine($"Result: {Q04.CountGreaterThan(array, x)}");
            //}
            #endregion

            #region 05
            //Console.WriteLine("ENTER THE ARRAY SIZE");
            //int n = int.Parse(Console.ReadLine());
            //Console.WriteLine("ENTER THE ARRAY NUMBERS");
            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //Console.WriteLine(Q05.IsPalindrome(arr) ? "YES" : "NO");
            #endregion

            #region 06
            //int[] arr = { 1, 2, 2, 3, 4, 4, 5 };
            //int[] result = Q06.RemoveDuplicates(arr);

            //Console.WriteLine(string.Join(" ", result)); 
            #endregion

            #region 07
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            //Q07.RemoveOddNumbers(numbers);

            //foreach (var num in numbers)
            //    Console.Write(num + " ");
            #endregion
        }
    }
}
