using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fulllibraryapp.Presentation.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanService _loanService;

        public LoansController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        public IActionResult Index()
        {
            // Logic from: LoanService.cs - Retrieves all active loans for display in the application.
            var activeLoans = _loanService.GetActiveLoans();
            return View(activeLoans);
        }

        public IActionResult History(int memberId)
        {
            // Logic from: LoanService.cs - Retrieves the loan history for a specific member or book.
            var loanHistory = _loanService.GetLoanHistory(memberId);
            return View(loanHistory);
        }

        public IActionResult Create()
        {
            // Logic from: LoanService.cs - Retrieves a list of books that are currently available for loan.
            var availableBooks = _loanService.GetAvailableBooks();
            return View(availableBooks);
        }

        [HttpPost]
        public IActionResult Create(Loan loan)
        {
            if (ModelState.IsValid)
            {
                // Logic from: LoanService.cs - Adds a new loan record to the system.
                _loanService.AddLoan(loan);
                return RedirectToAction(nameof(Index));
            }
            return View(loan);
        }

        public IActionResult Return(int loanId)
        {
            // Logic from: LoanService.cs - Processes the return of a loaned book and updates the loan record.
            _loanService.ReturnLoan(loanId);
            return RedirectToAction(nameof(Index));
        }
    }
}