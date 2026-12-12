
using Microsoft.AspNetCore.Mvc;
using shualeduri2web.Models;
using shualeduri2web.Repositories;

namespace shualeduri2web.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepository _repository;

        public BooksController(IBookRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index(string? search)
        {
            var books = _repository.GetAll(search);
            ViewBag.Search = search;

            return View(books);
        }

        public IActionResult Details(int id)
        {
            var book = _repository.GetById(id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid)
                return View(book);

            _repository.Add(book);

            TempData["Message"] = $"Added: {book.Title}";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var book = _repository.GetById(id);

            if (book == null)
                return NotFound();

            _repository.Delete(id);

            TempData["Message"] = $"Deleted: {book.Title}";

            return RedirectToAction(nameof(Index));
        }
    }
}
