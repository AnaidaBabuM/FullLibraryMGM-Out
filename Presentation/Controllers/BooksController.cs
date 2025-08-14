using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fulllibraryapp.Presentation.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            // Logic from: BookService.cs - Retrieves all books from the repository.
            var books = _bookService.GetAllBooks();
            return View(books);
        }

        public IActionResult Details(int id)
        {
            // Logic from: BookService.cs - Retrieves a book by its ID from the repository.
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            // Logic from: BookService.cs - Adds a new book to the repository.
            if (ModelState.IsValid)
            {
                _bookService.AddBook(book);
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        public IActionResult Edit(int id)
        {
            // Logic from: BookService.cs - Retrieves a book by its ID from the repository.
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Book book)
        {
            // Logic from: BookService.cs - Updates an existing book in the repository.
            if (id != book.BookID)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _bookService.UpdateBook(book);
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        public IActionResult Delete(int id)
        {
            // Logic from: BookService.cs - Retrieves a book by its ID from the repository.
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            // Logic from: BookService.cs - Deletes a book from the repository.
            _bookService.DeleteBook(id);
            return RedirectToAction(nameof(Index));
        }
    }
}