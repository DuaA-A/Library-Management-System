using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Entitiies.Enums;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services
{
    public class LoanService
    {
        private readonly LoanRepository loanRepo;
        private readonly BookRepository bookRepo;
        private readonly MembershipRepository membershipRepo;

        public LoanService(LoanRepository loanRepo, BookRepository bookRepo, MembershipRepository membershipRepo)
        {
            this.loanRepo = loanRepo;
            this.bookRepo = bookRepo;
            this.membershipRepo = membershipRepo;
        }

        public string BorrowBook(string isbn, Guid userId)
        {
            var book = bookRepo.GetBookById(isbn);
            if (book == null)
                return $"book with ISBN '{isbn}' not found";

            var membership = membershipRepo.GetByUserId(userId);
            if (membership == null)
                return "user does not have an active membership profile";

            if (book.AvailableCopies <= 0)
                return "book is not available for borrowing (no copies remaining)";

            int activeCount = loanRepo.GetActiveLoansByUserId(userId).Count;
            if (activeCount >= membership.MaxBorrowedBooks)
                return $"member has reached the maximum number of borrowed books ({membership.MaxBorrowedBooks})";

            var newLoan = new Loan
            {
                LoanId = Guid.NewGuid(),
                BookId = book.BookId,
                UserId = userId,
                LoanDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14),
                Status = LoanStatus.Active
            };

            if (!loanRepo.AddLoan(newLoan))
                return "loan could not be added";

            book.AvailableCopies -= 1;
            bookRepo.UpdateBook(book);

            string userName = membership.User?.FullName ?? "Member";
            return $"{book.Title} borrowed successfully by {userName}. due date is {newLoan.DueDate:yyyy-MM-dd}";
        }

        public string ReturnBook(string isbn, Guid userId)
        {
            var book = bookRepo.GetBookById(isbn);
            if (book == null) return "book not found";

            var activeLoan = loanRepo.GetAllLoans()
                .FirstOrDefault(l => l.BookId == book.BookId && l.UserId == userId && l.Status == LoanStatus.Active);

            if (activeLoan == null)
                return "no active loan found for this book and user";

            bool returned = loanRepo.ReturnLoan(activeLoan.LoanId, DateTime.UtcNow);
            if (!returned)
                return "failed to process the return";

            return $"{book.Title} returned successfully.";
        }

        public List<Loan> GetActiveLoans(Guid userId)
        {
            return loanRepo.GetActiveLoansByUserId(userId);
        }

        public List<Loan> GetOverdueLoans()
        {
            return loanRepo.GetAllLoans()
                .Where(loan => loan.Status == LoanStatus.Active && loan.DueDate < DateTime.UtcNow)
                .ToList();
        }
    }
}
