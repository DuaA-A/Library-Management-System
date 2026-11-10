using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using LibraryManagment.Entitiies;
using LibraryManagment.Entitiies.Enums;
using LibraryManagment.Repositories;

namespace LibraryManagment.Services{
    public class LoanService{
        private LoanRepository loanRepo;
        private BookRepository bookRepo;
        private MemberRepository memberRepo;

        public LoanService(LoanRepository loanRepo, BookRepository bookRepo, MemberRepository memberRepo){
            this.loanRepo = loanRepo;
            this.bookRepo = bookRepo;
            this.memberRepo = memberRepo;
        }


        public string BorrowBook(String isbn, Guid memberId){
            var bookExists = bookRepo.GetAllBooks().Any(b => b.ISBN == isbn);
            if (!bookExists)
                return $"Book with ISBN '{isbn}' not found.";

            var memberExists = memberRepo.GetAllMembers().Any(m => m.MemberId == memberId);
            if (!memberExists)
                return $"Member with ID '{memberId}' not found.";

            var book = bookRepo.GetBookById(isbn);
            var member = memberRepo.GetMemberById(memberId);
            
            if (book == null) return "Book not found";
            if (member == null) return "Member not found";
            if (!book.IsAvailable)
                return "Book is not available for borrowing";

            int ActiveCount = 0;
            foreach (var Loan in loanRepo.GetAllLoans())
                if (Loan.Member.MemberId == memberId && Loan.Status == Entitiies.Enums.LoanStatus.Active)
                    ActiveCount++;

            if (ActiveCount >= member.maxBorrowedBooks)
                return "Member has reached the maximum number of borrowed books";

            Loan NewLoan = new Loan(book, member, DateTime.Today, DateTime.Today.AddDays(14));

            if (!loanRepo.AddLoan(NewLoan))
                return "Loan could not be added.";

            book.IsAvailable = false;


            return $"{book.Title} Borrowed successfully by {member.Name}. Due date is {NewLoan.DueDate}";
        }


        public string ReturnBook(string isbn, Guid memberId){
            var book = bookRepo.GetBookById(isbn);
            var member = memberRepo.GetMemberById(memberId);

            if (book == null) return "Book not found";
            if (member == null) return "Member not found";

            Loan? activeLoan = null;
            foreach (var loan in loanRepo.GetAllLoans())
                if (loan.Book.ISBN == isbn && loan.Member.MemberId == memberId && loan.Status == Entitiies.Enums.LoanStatus.Active){
                    activeLoan = loan;
                    break;
                }

            if (activeLoan == null)
                return "No active loan found for this book and member";

            book.IsAvailable = true;
            activeLoan.ActualReturnDate = DateTime.Today;

            return $"{book.Title} returned successfully by {member.Name}.";
        }


        public List<Loan> GetActiveLoans(Guid memberId){
            var member = memberRepo.GetMemberById(memberId);
            if (member == null) return new List<Loan>();

            List<Loan> active = new List<Loan>();
            
            foreach(var loan in loanRepo.GetAllLoans())
                if(loan.Member.MemberId == memberId && loan.Status == LoanStatus.Active)
                    active.Add(loan);
            return active;
        }
    

        public List<Loan> GetOverdueLoans(){
            if (loanRepo.GetAllLoans() == null)
                return new List<Loan>();
            return loanRepo.GetAllLoans().Where(loan => loan.Status == LoanStatus.Active && loan.DueDate < DateTime.Today).ToList();
        }


    
    }


}
