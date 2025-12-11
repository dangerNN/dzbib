using dzbib.Services;
using dzbib.Models;

namespace dzbib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var ctx = new LibraryContext())
            {
                ctx.Database.EnsureCreated();
                if (!ctx.Libraries.Any())
                {
                    var lib = new Library
                    {
                        Name = "Головна бібліотека",
                        Address = "Вул. Київська 10"
                    };
                    ctx.Libraries.Add(lib);
                    ctx.SaveChanges();

                    ctx.Books.AddRange(
                        new Book { Title = "C# для начинающих", Author = "Гарри Джо", Year = 2019, Available = true, LibraryId = lib.LibraryId },
                        new Book { Title = "Компьютеры для чайников (такие книги реально есть, я в шоке)", Author = "Дэн Гукин", Year = 2013, Available = true, LibraryId = lib.LibraryId },
                        new Book { Title = "Изучаем SQL", Author = "Алан Болье", Year = 2004, Available = true, LibraryId = lib.LibraryId },
                        new Book { Title = "Girls und Panzer", Author = "Рюити Сайтания", Year = 2012, Available = false, LibraryId = lib.LibraryId }
                    );

                    ctx.SaveChanges();
                }

                var service = new LibraryService(ctx);

                service.IssueBook(3, "Даниил СС");
                var books = service.SearchBooks("SQL");
                var available = service.GetAvailableBooks();
                var readerBooks = service.GetBooksForReader("Даниил СС");

                Console.WriteLine("Поиск:");
                foreach (var b in books)
                    Console.WriteLine($"{b.Title} - {b.Author}");

                Console.WriteLine("Доступные книги:");
                foreach (var b in available)
                    Console.WriteLine($"{b.Title}");

                Console.WriteLine("Книги читателя:");
                foreach (var i in readerBooks)
                    Console.WriteLine($"{i.Book.Title} - {i.IssueDate}");


                //service.ClearAllIssues();



                Console.ReadLine();
            }
        }
    }
}
