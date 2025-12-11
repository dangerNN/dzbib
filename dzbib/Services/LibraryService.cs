using dzbib.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dzbib.Services
{
    public class LibraryService
    {
        private readonly LibraryContext _context;

        public LibraryService(LibraryContext ctx)
        {
            _context = ctx;
        }

        // 1. Видача книги
        public void IssueBook(int bookId, string readerName)
        {
            var book = _context.Books.Find(bookId);

            if (book == null || !book.Available)
                return;

            book.Available = false;

            _context.Issues.Add(new Issue
            {
                BookId = bookId,
                ReaderName = readerName,
                IssueDate = DateTime.Now
            });

            _context.SaveChanges();
        }
        public void ClearAllIssues()
        {
            _context.Issues.RemoveRange(_context.Issues);
            _context.SaveChanges();
        }


        // 2. Повернення
        public void ReturnBook(int bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null)
                return;

            book.Available = true;

            var issue = _context.Issues
                .Where(i => i.BookId == bookId && i.ReturnDate == null)
                .OrderByDescending(i => i.IssueDate)
                .FirstOrDefault();

            if (issue != null)
                issue.ReturnDate = DateTime.Now;

            _context.SaveChanges();
        }

        // 3. Пошук книги
        public List<Book> SearchBooks(string query)
        {
            return _context.Books
                .Where(b => EF.Functions.Like(b.Title, $"%{query}%") ||
                            EF.Functions.Like(b.Author, $"%{query}%"))
                .ToList();
        }

        // 4. Доступні книги
        public List<Book> GetAvailableBooks()
        {
            return _context.Books
                .Where(b => b.Available)
                .ToList();
        }

        // 5. Книги певного читача
        public List<Issue> GetBooksForReader(string reader)
        {
            return _context.Issues
                .Include(i => i.Book)
                .Where(i => i.ReaderName == reader)
                .ToList();
        }

        // 6. Найпопулярніші книги
        public List<object> GetPopularBooks()
        {
            return _context.Books
                .Select(b => new
                {
                    b.Title,
                    Count = b.Issues.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToList<object>();
        }

        // 7. Видано за останній місяць
        public List<Issue> GetIssuedLastMonth()
        {
            var date = DateTime.Now.AddMonths(-1);

            return _context.Issues
                .Include(i => i.Book)
                .Where(i => i.IssueDate >= date)
                .ToList();
        }

        // 8. К-сть виданих книг за рік
        public int GetIssuedCountForYear(int year)
        {
            return _context.Issues
                .Count(i => i.IssueDate.Year == year);
        }

        // 9. Популярні автори
        public List<object> GetPopularAuthors()
        {
            return _context.Books
                .GroupBy(b => b.Author)
                .Select(g => new
                {
                    Author = g.Key,
                    Count = g.Sum(b => b.Issues.Count)
                })
                .OrderByDescending(x => x.Count)
                .ToList<object>();
        }

        // 10. Найпопулярніша книга автора
        public List<object> GetBestBookForEachAuthor()
        {
            return _context.Books
                .GroupBy(b => b.Author)
                .Select(g => new
                {
                    Author = g.Key,
                    TopBook = g.OrderByDescending(b => b.Issues.Count).FirstOrDefault().Title,
                    Issues = g.Max(b => b.Issues.Count)
                })
                .ToList<object>();
        }

    }
}
