using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.Entitiies.Enums;

namespace DataAccessLayer.Entitiies
{
    public class Loan
    {
        public Guid LoanId { get; private set; }// in the constructor
        // add book id and member id as required
        public Guid BookId { get; set; }
        public Guid MemberId { get; set; }
        public Book? Book { get; private set; }
        public Member? Member { get; private set; }
        public DateTime LoanDate { get; private set; }
        public DateTime DueDate { get;  set; }
        public DateTime? ActualReturnDate { get; set; }
        public LoanStatus Status { get; private set; }

        private Loan()
        {
            Book = null!;
            Member = null!;
        }

        public Loan(Guid bookId, Guid memberId, DateTime loanDate, DateTime dueDate)
        {
            LoanId = Guid.NewGuid();
            BookId = bookId;
            MemberId = memberId;
            LoanDate = loanDate;
            DueDate = dueDate; //don't force chnage the database, AddDays(14) ==> put it in the service layer 
            Status = LoanStatus.Active;

        }
    }
}
