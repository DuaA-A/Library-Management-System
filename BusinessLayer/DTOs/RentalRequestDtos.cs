using System;
using DataAccessLayer.Entitiies.Enums;

namespace BusinessLayer.DTOs
{
    public class RentalRequestDto
    {
        public Guid RentalRequestId { get; set; }
        public Guid BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookAuthor { get; set; } = string.Empty;
        public string BookIsbn { get; set; } = string.Empty;
        public Guid MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public RentalStatus Status { get; set; }
        public string StatusName => Status.ToString();
    }

    public class CreateRentalRequestDto
    {
        public Guid BookId { get; set; }
    }
}
