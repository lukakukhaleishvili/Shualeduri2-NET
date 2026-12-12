
using shualeduri2web.Models;

namespace shualeduri2web.Repositories
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll(string? search);
        Book? GetById(int id);
        void Add(Book book);
        bool Delete(int id);
    }
}
