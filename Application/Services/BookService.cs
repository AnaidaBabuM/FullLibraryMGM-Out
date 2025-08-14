using System.Collections.Generic;
using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;

namespace Fulllibraryapp.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public IEnumerable<Book> GetAllBooks()
        {
            // Logic from: BookService.cs - Retrieves all books from the repository.
            return _bookRepository.GetAllBooks();
        }

        public Book GetBookById(int bookId)
        {
            // Logic from: BookService.cs - Retrieves a book by its ID from the repository.
            return _bookRepository.GetBookById(bookId);
        }

        public void AddBook(Book book)
        {
            // Logic from: BookService.cs - Adds a new book to the repository.
            _bookRepository.InsertBook(book);
        }

        public void UpdateBook(Book book)
        {
            // Logic from: BookService.cs - Updates an existing book in the repository.
            _bookRepository.UpdateBook(book);
        }

        public void DeleteBook(int bookId)
        {
            // Logic from: BookService.cs - Deletes a book from the repository.
            _bookRepository.RemoveBook(bookId);
        }
    }
}