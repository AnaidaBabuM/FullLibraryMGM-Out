using System.Collections.Generic;
using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;
using Fulllibraryapp.Infrastructure.Data;

namespace Fulllibraryapp.Infrastructure.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly ApplicationDbContext _context;

        public LoanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Loan> GetActiveLoans()
        {
            // Logic from: LoanRepository.cs - Retrieves all active loans from the database.
            return _context.Loans.Where(loan => loan.Status == "Active").ToList();
        }

        public IEnumerable<Loan> GetLoanHistory(int memberId)
        {
            // Logic from: LoanRepository.cs - Retrieves the loan history for a specific member or book.
            return _context.Loans.Where(loan => loan.MemberID == memberId).ToList();
        }

        public void InsertLoan(Loan loan)
        {
            // Logic from: LoanRepository.cs - Inserts a new loan record into the database.
            _context.Loans.Add(loan);
            _context.SaveChanges();
        }

        public void UpdateLoan(Loan loan)
        {
            // Logic from: LoanRepository.cs - Updates an existing loan record, typically for returns or extensions.
            _context.Loans.Update(loan);
            _context.SaveChanges();
        }

        public IEnumerable<Book> GetAvailableBooks()
        {
            // Logic from: LoanRepository.cs - Retrieves a list of books that are currently available for loan.
            return _context.Books.Where(book => !_context.Loans.Any(loan => loan.BookID == book.BookID && loan.Status == "Active")).ToList();
        }
    }
}