namespace ASSIGMENT04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<BOOK> books = new List<BOOK>
            {
                new BOOK("Clean Code", "Robert Martin", "12345", new DateTime(2008, 8, 1), 450.75),
                new BOOK("The Pragmatic Programmer", "Andrew Hunt", "67890", new DateTime(1999, 10, 30), 320.50)
            };

            BOOKFUNCTIONS bf = new BOOKFUNCTIONS();
            LIBRARYENGINE lib = new LIBRARYENGINE();

            Console.WriteLine("=== Using ToString Override ===");
            foreach (var book in books)
            {
                Console.WriteLine(book.ToString());
            }

            Console.WriteLine("\n=== Using User Defined Delegate (Title) ===");
            lib.ProcessBooks(books, bf.GetTitle);

            Console.WriteLine("\n=== Using Built-in Func Delegate (Author) ===");
            Func<BOOK, string> builtInFunc = bf.GetAuthor;
            foreach (var book in books)
            {
                Console.WriteLine(builtInFunc(book));
            }

            Console.WriteLine("\n=== Using Anonymous Method (ISBN) ===");
            lib.ProcessBooks(books, delegate (BOOK b) { return b.ISBN; });

            Console.WriteLine("\n=== Using Lambda Expression (Publication Date) ===");
            lib.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());

            Console.WriteLine("\n=== Using Delegate for Price ===");
            lib.ProcessBooks(books, bf.GetPrice);
        }
    }
}
