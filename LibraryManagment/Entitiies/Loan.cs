using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagment.Entitiies.Enums;

namespace LibraryManagment.Entitiies{
    public class Loan{
        public Guid LoanId { get; private set; } = Guid.NewGuid();// in the constructor
        public Book Book { get; private set; }
        public Member Member { get; private set; }
        public DateTime LoanDate { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime? ActualReturnDate { get; private set; } = null;
        public LoanStatus Status { get; private set; }

        public Loan(Book book, Member member, DateTime loanDate){
            Book = book;
            Member = member;
            LoanDate = loanDate;
            DueDate = loanDate.AddDays(14);//don't force chnage the database, AddDays(14) ==> put it in the service layer 
            Status = LoanStatus.Active;

        }


//---------------------------------any method or change put it in the service layer
        public bool IsOverdue => Status == LoanStatus.Active && DueDate < DateTime.Today;

        public void Return() { //break single responsibility
            ActualReturnDate = DateTime.Today;
            Status = LoanStatus.Returned;
        }

    }
}
