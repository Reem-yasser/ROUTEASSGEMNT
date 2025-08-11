using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT02
{
    internal class Q04
    {
        internal static int CountGreaterThan(int[] arr, int x)
        {
            int count = 0;
            foreach (int num in arr)
            {
                if (num > x)
                    count++;
            }
            return count;
        }
    }
}
