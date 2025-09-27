using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT04
{

    public class BOOK
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }
        public double Price { get; set; }

    
        public BOOK(string title, string author, string isbn, DateTime publicationDate, double price)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationDate = publicationDate;
            Price = price;
        }

   
        public override string ToString()
        {
            return $"Title: {Title}, Author: {Author}, ISBN: {ISBN}, " +
                   $"Publication Date: {PublicationDate.ToShortDateString()}, Price: {Price:C}";
        }
    }
    public delegate string BookDelegate(BOOK b);
}
