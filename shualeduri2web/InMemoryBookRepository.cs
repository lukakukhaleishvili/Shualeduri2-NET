
using shualeduri2web.Models;

namespace shualeduri2web.Repositories
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new()
        {
            new Book { Id = 1, Title = "Vepkhistkaosani", Author = "Shota Rustaveli", Year = 1200, Price = 35.00m },
            new Book { Id = 2, Title = "Clean Code", Author = "Robert C. Martin", Year = 2008, Price = 89.90m },
            new Book { Id = 3, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Year = 1999, Price = 75.50m },
            new Book { Id = 4, Title = "Refactoring", Author = "Martin Fowler", Year = 2018, Price = 82.00m },
            new Book { Id = 5, Title = "Clean Architecture", Author = "Robert C. Martin", Year = 2017, Price = 95.00m }
        };

        private readonly object _lock = new();

        public IEnumerable<Book> GetAll(string? search)
        {
            lock (_lock)
            {
                var query = _books.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(b =>
                        b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        b.Author.Contains(search, StringComparison.OrdinalIgnoreCase));
                }

                return query.OrderBy(b => b.Title).ToList();
            }
        }

        public Book? GetById(int id)
        {
            lock (_lock)
            {
                return _books.FirstOrDefault(b => b.Id == id);
            }
        }

        public void Add(Book book)
        {
            lock (_lock)
            {
                book.Id = _books.Max(b => b.Id) + 1;
                _books.Add(book);
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                var book = _books.FirstOrDefault(b => b.Id == id);

                if (book == null)
                    return false;

                _books.Remove(book);
                return true;
            }
        }
    }
}
