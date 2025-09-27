using ASSIGMENT04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;


namespace ASSIGMENT04
{
    
    public class BOOKFUNCTIONS
    {
        public string GetTitle(BOOK b) => b.Title;
        public string GetAuthor(BOOK b) => b.Author;

        public string GetPrice(BOOK b) => b.Price.ToString("C");
    }
}
