using DataAccessLayer.Entitiies;
using DataAccessLayer.Entitiies.Enums;
using DataAccessLayer.Repositories;
using BusinessLayer.DTOs.Requests;
using BusinessLayer.DTOs.Responses;
namespace BusinessLayer.Services{
    public class LoanService{
        private readonly LoanRepository loanRepo;
        private readonly BookRepository bookRepo;
        private readonly MemberRepository memberRepo;

        public LoanService(LoanRepository loanRepo, BookRepository bookRepo, MemberRepository memberRepo){
            this.loanRepo = loanRepo;
            this.bookRepo = bookRepo;
            this.memberRepo = memberRepo;
        }

        public string BorrowBook(string isbn, Guid memberId){
            var book = bookRepo.GetBookById(isbn);
            if (book == null)
                return $"book with ISBN '{isbn}' not found";

            var member = memberRepo.GetMemberById(memberId);
            if (member == null)
                return $"member with id '{memberId}' not found";

            if (book.AvailableCopies <= 0)
                return "book is not available for borrowing (no copies remaining)";

            int activeCount = loanRepo.GetActiveLoansByMemberId(memberId).Count;
            if (activeCount >= member.MaxBorrowedBooks)
                return $"member has reached the maximum number of borrowed books ({member.MaxBorrowedBooks})";

            var newLoan = new Loan {
                LoanId = Guid.NewGuid(),
                BookId = book.BookId,
                MemberId = memberId,
                LoanDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14),
                Status = LoanStatus.Active
            };

            if (!loanRepo.AddLoan(newLoan))
                return "loan could not be added";

            book.AvailableCopies -= 1;
            bookRepo.UpdateBook(book);

            string memberName = member.User?.FullName ?? "member";
            return $"{book.Title} borrowed successfully by {memberName}. due date is {newLoan.DueDate:yyyy-MM-dd}";
        }

        public string ReturnBook(string isbn, Guid memberId){
            var book = bookRepo.GetBookById(isbn);
            if (book == null) return "book not found";

            var member = memberRepo.GetMemberById(memberId);
            if (member == null) return "member not found";

            var activeLoan = loanRepo.GetAllLoans()
                .FirstOrDefault(l => l.BookId == book.BookId && l.MemberId == memberId && l.Status == LoanStatus.Active);

            if (activeLoan == null)
                return "no active loan found for this book and member";

            bool returned = loanRepo.ReturnLoan(activeLoan.LoanId, DateTime.UtcNow);
            if (!returned)
                return "failed to process the return";

            string memberName = member.User?.FullName ?? "member";
            return $"{book.Title} returned successfully by {memberName}.";
        }

        public List<Loan> GetActiveLoans(Guid memberId){
            return loanRepo.GetActiveLoansByMemberId(memberId);
        }

        public List<Loan> GetOverdueLoans(){
            return loanRepo.GetAllLoans()
                .Where(loan => loan.Status == LoanStatus.Active && loan.DueDate < DateTime.UtcNow)
                .ToList();
        }
    }
}
