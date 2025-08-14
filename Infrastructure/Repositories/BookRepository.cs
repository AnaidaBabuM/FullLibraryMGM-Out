using System.Collections.Generic;
using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;
using Fulllibraryapp.Infrastructure.Data;

namespace Fulllibraryapp.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAllBooks()
        {
            // Logic from: BookRepository.cs - Retrieves all books from the database.
            return _context.Books;
        }

        public Book GetBookById(int bookId)
        {
            // Logic from: BookRepository.cs - Retrieves a book by its ID from the database.
            return _context.Books.Find(bookId);
        }

        public void InsertBook(Book book)
        {
            // Logic from: BookRepository.cs - Inserts a new book into the database.
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void UpdateBook(Book book)
        {
            // Logic from: BookRepository.cs - Updates an existing book in the database.
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void RemoveBook(int bookId)
        {
            // Logic from: BookRepository.cs - Removes a book from the database.
            var book = _context.Books.Find(bookId);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }
    }
}