using System;

namespace BusinessLayer.DTOs.Responses
{
    public class MembershipResponse
    {
        public Guid MembershipId { get; set; }
        public Guid UserId { get; set; } 
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsPremiumMember { get; set; }
        public int MaxBorrowedBooks { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
