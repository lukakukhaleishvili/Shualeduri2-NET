
using Microsoft.AspNetCore.Mvc.RazorPages;
using shualeduri2web.Repositories;

namespace shualeduri2web.Pages
{
    public class StatsModel : PageModel
    {
        private readonly IBookRepository _repository;

        public StatsModel(IBookRepository repository)
        {
            _repository = repository;
        }

        public int TotalBooks { get; set; }
        public double AveragePrice { get; set; }
        public string OldestBook { get; set; } = string.Empty;
        public string NewestBook { get; set; } = string.Empty;

        public List<AuthorStat> BooksByAuthor { get; set; } = new();

        public void OnGet()
        {
            var books = _repository.GetAll(null).ToList();

            TotalBooks = books.Count;

            AveragePrice = books.Any()
                ? (double)books.Average(b => b.Price)
                : 0;

            OldestBook = books.OrderBy(b => b.Year)
                .Select(b => $"{b.Title} ({b.Year})")
                .FirstOrDefault() ?? "None";

            NewestBook = books.OrderByDescending(b => b.Year)
                .Select(b => $"{b.Title} ({b.Year})")
                .FirstOrDefault() ?? "None";

            BooksByAuthor = books
                .GroupBy(b => b.Author)
                .Select(g => new AuthorStat
                {
                    Author = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(a => a.Count)
                .ToList();
        }
    }

    public class AuthorStat
    {
        public string Author { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
