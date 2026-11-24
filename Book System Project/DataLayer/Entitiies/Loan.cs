using System;
using DataAccessLayer.Entitiies.Enums;

namespace DataAccessLayer.Entitiies
{
    public class Loan
    {
        public Guid LoanId { get; set; }
        public Guid BookId { get; set; }
        public Guid UserId { get; set; }
        public Book? Book { get; set; }
        public ApplicationUser? User { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public LoanStatus Status { get; set; }
    }
}
