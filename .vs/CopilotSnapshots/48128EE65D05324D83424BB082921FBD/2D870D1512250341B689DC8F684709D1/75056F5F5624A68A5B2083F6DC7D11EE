using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories{
    public class LoanRepository{
        private readonly LibraryDbContext _context;

        public LoanRepository(LibraryDbContext context){
            _context = context;
        }

        public bool AddLoan(Loan loan){
            _context.Loans.Add(loan);
            _context.SaveChanges();
            return true;
        }

        public List<Loan> GetAllLoans(){
            return _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .ToList(); // put them in the memory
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
