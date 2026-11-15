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
        private readonly MemberRepository memberRepo;

        public LoanService(LoanRepository loanRepo, BookRepository bookRepo, MemberRepository memberRepo)
        {
            this.loanRepo = loanRepo;
            this.bookRepo = bookRepo;
            this.memberRepo = memberRepo;
        }

        public string BorrowBook(string isbn, Guid memberId)
        {
            var book = bookRepo.GetBookById(isbn);
            if (book == null)
                return $"Book with ISBN '{isbn}' not found.";

            var member = memberRepo.GetMemberById(memberId);
            if (member == null)
                return $"Member with ID '{memberId}' not found.";

            if (book.AvailableCopies <= 0)
                return "Book is not available for borrowing (no copies remaining).";

            int activeCount = loanRepo.GetActiveLoansByMemberId(memberId).Count;
            if (activeCount >= member.MaxBorrowedBooks)
                return $"Member has reached the maximum number of borrowed books ({member.MaxBorrowedBooks}).";

            var newLoan = new Loan(book.BookId, memberId, DateTime.UtcNow, DateTime.UtcNow.AddDays(14));

            if (!loanRepo.AddLoan(newLoan))
                return "Loan could not be added.";

            book.AvailableCopies -= 1;
            bookRepo.UpdateBook(book);

            string memberName = member.User?.FullName ?? "Member";
            return $"{book.Title} borrowed successfully by {memberName}. Due date is {newLoan.DueDate:yyyy-MM-dd}.";
        }

        public string ReturnBook(string isbn, Guid memberId)
        {
            var book = bookRepo.GetBookById(isbn);
            if (book == null) return "Book not found.";

            var member = memberRepo.GetMemberById(memberId);
            if (member == null) return "Member not found.";

            var activeLoan = loanRepo.GetAllLoans()
                .FirstOrDefault(l => l.BookId == book.BookId && l.MemberId == memberId && l.Status == LoanStatus.Active);

            if (activeLoan == null)
                return "No active loan found for this book and member.";

            bool returned = loanRepo.ReturnLoan(activeLoan.LoanId, DateTime.UtcNow);
            if (!returned)
                return "Failed to process the return.";

            string memberName = member.User?.FullName ?? "Member";
            return $"{book.Title} returned successfully by {memberName}.";
        }

        public List<Loan> GetActiveLoans(Guid memberId)
        {
            return loanRepo.GetActiveLoansByMemberId(memberId);
        }

        public List<Loan> GetOverdueLoans()
        {
            return loanRepo.GetAllLoans()
                .Where(loan => loan.Status == LoanStatus.Active && loan.DueDate < DateTime.UtcNow)
                .ToList();
        }
    }
}
