using System;
using DataAccessLayer.Entitiies.Enums;

namespace BusinessLayer.DTOs.Responses
{
    public class LoanResponse
    {
        public Guid LoanId { get; set; }
        public Guid BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookIsbn { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public LoanStatus Status { get; set; }
    }
}
