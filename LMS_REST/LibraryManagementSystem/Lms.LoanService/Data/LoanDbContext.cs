using Lms.LoanService.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;


namespace Lms.LoanService.Data
{
    public class LoanDbContext : DbContext
    {
        public LoanDbContext(DbContextOptions<LoanDbContext> options) : base(options) { }

        public DbSet<Loan> Loans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Loan>().HasData(
                new Loan
                {
                    LoanId = 1,
                    BookId = 101,
                    UserId = 1,
                    LoanDate = DateTime.Now.AddDays(-10),
                    ReturnDate = null,
                    IsReturned = false
                },
                new Loan
                {
                    LoanId = 2,
                    BookId = 102,
                    UserId = 2,
                    LoanDate = DateTime.Now.AddDays(-5),
                    ReturnDate = null,
                    IsReturned = false
                }
            );
        }

    }
}
