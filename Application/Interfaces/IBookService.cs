using Fulllibraryapp.Domain.Entities;

namespace Fulllibraryapp.Application.Interfaces
{
    public interface IBookService
    {
        // Logic from: BookService.cs - Retrieves all books from the repository.
        IEnumerable<Book> GetAllBooks();

        // Logic from: BookService.cs - Retrieves a book by its ID from the repository.
        Book GetBookById(int bookId);

        // Logic from: BookService.cs - Adds a new book to the repository.
        void AddBook(Book book);

        // Logic from: BookService.cs - Updates an existing book in the repository.
        void UpdateBook(Book book);

        // Logic from: BookService.cs - Deletes a book from the repository.
        void DeleteBook(int bookId);
    }
}