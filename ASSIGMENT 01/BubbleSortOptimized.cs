using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT_01
{
    internal class BubbleSortOptimized
    {
        private static bool IsSorted(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                    return false;
            }
            return true;
        }

        public static void OptimizedBubbleSort(int[] arr)
        {
            int n = arr.Length;

        
            if (IsSorted(arr))
            {
                Console.WriteLine("Array is already sorted.");
                return;
            }

      
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }
        public static void PrintArray(int[] arr)
        {
            foreach (int item in arr)
                Console.Write(item + " ");
            Console.WriteLine();
        }
    }
}
