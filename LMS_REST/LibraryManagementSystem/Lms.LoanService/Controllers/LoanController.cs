using Lms.LoanService.Models;
using Lms.LoanService.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Lms.LoanService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Loan>>> GetAllLoans()
        {
            return Ok(await _loanService.GetAllLoansAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Loan>> GetLoanById(int id)
        {
            var loan = await _loanService.GetLoanByIdAsync(id);
            if (loan == null) return NotFound();
            return Ok(loan);
        }

        [HttpPost]
        public async Task<ActionResult<Loan>> AddLoan(Loan loan)
        {
            var newLoan = await _loanService.AddLoanAsync(loan);
            return CreatedAtAction(nameof(GetLoanById), new { id = newLoan.LoanId }, newLoan);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLoan(int id, Loan loan)
        {
            var updatedLoan = await _loanService.UpdateLoanAsync(id, loan);
            if (updatedLoan == null) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoan(int id)
        {
            var isDeleted = await _loanService.DeleteLoanAsync(id);
            if (!isDeleted) return NotFound();
            return NoContent();
        }
    }
}