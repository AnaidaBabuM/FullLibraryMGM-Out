using Fulllibraryapp.Domain.Entities;

namespace Fulllibraryapp.Application.Interfaces
{
    public interface IBookRepository
    {
        // Logic from: BookRepository.cs - Retrieves all books from the database.
        IEnumerable<Book> GetAllBooks();

        // Logic from: BookRepository.cs - Retrieves a book by its ID from the database.
        Book GetBookById(int bookId);

        // Logic from: BookRepository.cs - Inserts a new book into the database.
        void InsertBook(Book book);

        // Logic from: BookRepository.cs - Updates an existing book in the database.
        void UpdateBook(Book book);

        // Logic from: BookRepository.cs - Removes a book from the database.
        void RemoveBook(int bookId);
    }
}