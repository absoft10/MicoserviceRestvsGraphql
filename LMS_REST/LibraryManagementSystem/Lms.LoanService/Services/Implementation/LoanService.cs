using Lms.LoanService.Data;
using Lms.LoanService.Models;
using Lms.LoanService.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace Lms.LoanService.Services.Implementation
{
    public class LoanService : ILoanService
    {
        private readonly LoanDbContext _context;

        public LoanService(LoanDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Loan>> GetAllLoansAsync()
        {
            return await _context.Loans.ToListAsync();
        }

        public async Task<Loan> GetLoanByIdAsync(int id)
        {
            return await _context.Loans.FindAsync(id);
        }

        public async Task<Loan> AddLoanAsync(Loan loan)
        {
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<Loan> UpdateLoanAsync(int id, Loan loan)
        {
            var existingLoan = await _context.Loans.FindAsync(id);
            if (existingLoan == null) return null;

            existingLoan.BookId = loan.BookId;
            existingLoan.UserId = loan.UserId;
            existingLoan.LoanDate = loan.LoanDate;
            existingLoan.ReturnDate = loan.ReturnDate;
            existingLoan.IsReturned = loan.IsReturned;

            await _context.SaveChangesAsync();
            return existingLoan;
        }

        public async Task<bool> DeleteLoanAsync(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null) return false;

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
