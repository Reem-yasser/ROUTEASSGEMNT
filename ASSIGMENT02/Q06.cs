using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT02
{
    internal class Q06
    {
        internal static int[] RemoveDuplicates(int[] arr)
        {
            List<int> unique = new List<int>();

            foreach (int num in arr)
            {
                if (!unique.Contains(num))
                    unique.Add(num);
            }
            return unique.ToArray();
        }
    }
}
