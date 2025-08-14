using Fulllibraryapp.Domain.Entities;

namespace Fulllibraryapp.Application.Interfaces
{
    public interface ILoanRepository
    {
        // Logic from: LoanRepository.cs - Retrieves all active loans from the database.
        IEnumerable<Loan> GetActiveLoans();

        // Logic from: LoanRepository.cs - Retrieves the loan history for a specific member or book.
        IEnumerable<Loan> GetLoanHistory(int memberId);

        // Logic from: LoanRepository.cs - Inserts a new loan record into the database.
        void InsertLoan(Loan loan);

        // Logic from: LoanRepository.cs - Updates an existing loan record, typically for returns or extensions.
        void UpdateLoan(Loan loan);

        // Logic from: LoanRepository.cs - Retrieves a list of books that are currently available for loan.
        IEnumerable<Book> GetAvailableBooks();
    }
}