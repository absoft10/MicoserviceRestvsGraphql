using Lms.LoanService.Models;

namespace Lms.LoanService.Services.Interface
{
    public interface ILoanService
    {
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<Loan> GetLoanByIdAsync(int id);
        Task<Loan> AddLoanAsync(Loan loan);
        Task<Loan> UpdateLoanAsync(int id, Loan loan);
        Task<bool> DeleteLoanAsync(int id);
    }
}
