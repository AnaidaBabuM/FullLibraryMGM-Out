using System.Collections.Generic;
using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;

namespace Fulllibraryapp.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;

        public LoanService(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public IEnumerable<Loan> GetActiveLoans()
        {
            // Logic from: LoanService.cs - Retrieves all active loans for display in the application.
            return _loanRepository.GetActiveLoans();
        }

        public IEnumerable<Loan> GetLoanHistory(int memberId)
        {
            // Logic from: LoanService.cs - Retrieves the loan history for a specific member or book.
            return _loanRepository.GetLoanHistory(memberId);
        }

        public void AddLoan(Loan loan)
        {
            // Logic from: LoanService.cs - Adds a new loan record to the system.
            _loanRepository.InsertLoan(loan);
        }

        public void ReturnLoan(int loanId)
        {
            // Logic from: LoanService.cs - Processes the return of a loaned book and updates the loan record.
            var loan = _loanRepository.GetLoanHistory(loanId); // Assuming this retrieves the specific loan
            if (loan != null)
            {
                loan.Status = "Returned"; // Assuming 'Status' is a property of Loan
                _loanRepository.UpdateLoan(loan);
            }
        }

        public IEnumerable<Book> GetAvailableBooks()
        {
            // Logic from: LoanService.cs - Retrieves a list of books that are currently available for loan.
            return _loanRepository.GetAvailableBooks();
        }
    }
}