namespace ASSIGMENT_01
{
    internal class Program
    {

        static void Main(string[] args)
        {
            #region Q01
            //int[] data = { 5 , 4 , 3 , 2 , 1 };
            //int[] data = { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Original array:");
            //BubbleSortOptimized.PrintArray(data);

            //BubbleSortOptimized.OptimizedBubbleSort(data);

            //Console.WriteLine("Final array:");
            //BubbleSortOptimized.PrintArray(data); 
            #endregion


            #region Q02
            var intRange = new Range<int>(5, 15);
            Console.WriteLine("5 in range? " + intRange.IsInRange(5));
            Console.WriteLine("Length: " + FormatLength(intRange.Length()));

            // Doubles
            var doubleRange = new Range<double>(2.5, 6.8);
            Console.WriteLine("4.2 in range? " + doubleRange.IsInRange(4.2));
            Console.WriteLine("Length: " +FormatLength(doubleRange.Length()));
        }

        static string FormatLength(double? length)
        {
            return length.HasValue ? length.Value.ToString("0.##") : "N/A (Unsupported Type)";
        }
        #endregion
    }
}
