using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT02
{
    internal class Q02
    {
        internal static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();
            foreach (var num in numbers)
            {
                if (num % 2 == 0)
                    evens.Add(num);
            }
            return evens;
        }
    }
}
