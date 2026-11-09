using LibraryManagment.Data;
using LibraryManagment.Entitiies;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagment.Repositories{
    public class LoanRepository{
        private readonly LibraryDbContext _context;

        public LoanRepository(LibraryDbContext context){
            _context = context;
        }

        public bool AddLoan(Loan loan){
            if (loan == null)
                return false;

            if (loan.Book == null || loan.Member == null)
                return false;

            if (loan.LoanId == Guid.Empty)
                return false;

            if (_context.Loans.Any(existingLoan => existingLoan.LoanId == loan.LoanId))
                return false;

            _context.Loans.Add(loan);

            _context.SaveChanges();

            return true;
        }

        public List<Loan> GetAllLoans(){
            return _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .ToList();
        }
        public Loan? GetLoanById(Guid loanId){
            if (loanId == Guid.Empty)
                return null;

            return _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefault(l => l.LoanId == loanId);
        }
    }
}
