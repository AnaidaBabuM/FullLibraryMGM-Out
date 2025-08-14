using Fulllibraryapp.Domain.Entities;

namespace Fulllibraryapp.Application.Interfaces
{
    public interface ILoanService
    {
        // Logic from: LoanService.cs - Retrieves all active loans for display in the application.
        IEnumerable<Loan> GetActiveLoans();

        // Logic from: LoanService.cs - Retrieves the loan history for a specific member or book.
        IEnumerable<Loan> GetLoanHistory(int memberId);

        // Logic from: LoanService.cs - Adds a new loan record to the system.
        void AddLoan(Loan loan);

        // Logic from: LoanService.cs - Processes the return of a loaned book and updates the loan record.
        void ReturnLoan(int loanId);

        // Logic from: LoanService.cs - Retrieves a list of books that are currently available for loan.
        IEnumerable<Book> GetAvailableBooks();
    }
}