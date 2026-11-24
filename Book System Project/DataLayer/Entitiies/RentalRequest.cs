using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.Entitiies.Enums;

namespace DataAccessLayer.Entitiies
{
    public class RentalRequest
    {
        public Guid RentalRequestId { get; set; }
        public Guid BookId { get; set; }
        public Guid UserId { get; set; }
        public Book? Book { get; set; }
        public ApplicationUser? User { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }
        public RentalStatus Status { get; set; } = RentalStatus.Pending;
    }
}
