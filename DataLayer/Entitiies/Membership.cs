using System;

namespace DataAccessLayer.Entitiies
{
    public class Membership
    {
        public Guid MembershipId { get; set; }
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public bool IsPremiumMember { get; set; } = false;
        public int MaxBorrowedBooks { get; set; } = 3;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
