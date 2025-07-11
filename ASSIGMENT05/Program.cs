namespace ASSIGMENT05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q19

            //Console.Write("Enter size of identity matrix: ");
            //int n = int.Parse(Console.ReadLine());

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //    {
            //        if (i == j)
            //            Console.Write("1 ");
            //        else
            //            Console.Write("0 ");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region Q20

            //int[] arr = { 1, 2, 3, 4, 5 };
            //int sum = 0;

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    sum += arr[i];
            //}
            //Console.WriteLine("Sum of all elements: " + sum);


            #endregion

            #region Q21

            //int[] arr1 = { 3, 5, 7 };
            //int[] arr2 = { 2, 6, 8 };

            //int[] merged = arr1.Concat(arr2).ToArray();
            //Array.Sort(merged);

            //Console.WriteLine("Merged and sorted array: " + string.Join(" ", merged));

            #endregion

            #region Q22

            //int[] arr = { 1, 2, 2, 3, 1, 4 };
            //Dictionary<int, int> freq = new Dictionary<int, int>();

            //foreach (int num in arr)
            //{
            //    if (freq.ContainsKey(num))
            //        freq[num]++;
            //    else
            //        freq[num] = 1;
            //}

            //foreach (var pair in freq)
            //    Console.WriteLine($"Element {pair.Key} appears {pair.Value} times.");


            #endregion

            #region Q23

            //int[] arr = { 4, 9, 1, 7, 3 };

            //int max = arr[0], min = arr[0];
            //foreach (int num in arr)
            //{
            //    if (num > max) max = num;
            //    if (num < min) min = num;
            //}

            //Console.WriteLine("Max: " + max);
            //Console.WriteLine("Min: " + min);


            #endregion

            #region Q24

            //int[] arr = { 4, 1, 9, 7, 3 };
            //int first = int.MinValue, second = int.MinValue;

            //foreach (int num in arr)
            //{
            //    if (num > first)
            //    {
            //        second = first;
            //        first = num;
            //    }
            //    else if (num > second && num != first)
            //    {
            //        second = num;
            //    }
            //}
            //Console.WriteLine("Second Largest: " + second);

            #endregion

            #region Q25

            //Console.Write("Enter array values (space separated): ");
            //int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();

            //Dictionary<int, int> firstIndex = new Dictionary<int, int>();
            //int maxDistance = 0;

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (!firstIndex.ContainsKey(arr[i]))
            //        firstIndex[arr[i]] = i;
            //    else
            //        maxDistance = Math.Max(maxDistance, i - firstIndex[arr[i]]);
            //}

            //Console.WriteLine("Longest distance between two equal cells: " + maxDistance);


            #endregion

            #region Q26
            //Console.Write("Enter The Word (space separated): ");
            //string input = Console.ReadLine();
            //string[] words = input.Split(' ');
            //Array.Reverse(words);
            //Console.WriteLine(string.Join(" ", words));

            #endregion


            #region Q28

            //int[] arr = { 1, 2, 3, 4, 5 };
            //Array.Reverse(arr);
            //Console.WriteLine("Reversed Array: " + string.Join(" ", arr));

            #endregion
        }
    }
}
