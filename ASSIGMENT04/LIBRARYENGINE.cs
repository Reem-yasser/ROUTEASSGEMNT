using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT04
{
    public class LIBRARYENGINE
    {
        public void ProcessBooks(List<BOOK> books, BookDelegate func)
        {
            if (books ?.Count>0)
            foreach (var book in books)
            {
                Console.WriteLine(func(book));
            }
        }
    }
}
