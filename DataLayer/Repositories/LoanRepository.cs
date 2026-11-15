using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Entitiies.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class LoanRepository
    {
        private readonly LibraryDbContext _context;

        public LoanRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public bool AddLoan(Loan loan)
        {
            if (loan == null) return false;

            try
            {
                _context.Loans.Add(loan);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Loan> GetAllLoans()
        {
            return _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                    .ThenInclude(m => m!.User)
                .AsNoTracking()
                .ToList();
        }

        public Loan? GetLoanById(Guid loanId)
        {
            if (loanId == Guid.Empty)
                return null;

            return _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                    .ThenInclude(m => m!.User)
                .FirstOrDefault(l => l.LoanId == loanId);
        }

        public List<Loan> GetActiveLoansByMemberId(Guid memberId)
        {
            return _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                    .ThenInclude(m => m!.User)
                .Where(l => l.MemberId == memberId && l.Status == LoanStatus.Active)
                .ToList();
        }

        public bool ReturnLoan(Guid loanId, DateTime returnDate)
        {
            var loan = _context.Loans
                .Include(l => l.Book)
                .FirstOrDefault(l => l.LoanId == loanId);

            if (loan == null) return false;

            loan.ActualReturnDate = returnDate;
            _context.Entry(loan).Property(l => l.Status).CurrentValue = LoanStatus.Returned;

            if (loan.Book != null)
            {
                loan.Book.AvailableCopies += 1;
            }

            _context.SaveChanges();
            return true;
        }

        public bool UpdateLoan(Loan loan)
        {
            if (loan == null) return false;

            try
            {
                _context.Loans.Update(loan);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
