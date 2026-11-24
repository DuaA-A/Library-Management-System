using System;
using DataAccessLayer.Entitiies.Enums;

namespace BusinessLayer.DTOs.Responses
{
    public class RentalRequestResponse
    {
        public Guid RentalRequestId { get; set; }
        public Guid BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookAuthor { get; set; } = string.Empty;
        public string BookIsbn { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public RentalStatus Status { get; set; }
        public string StatusName => Status.ToString();
    }
}
