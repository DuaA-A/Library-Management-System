using System;

namespace BusinessLayer.DTOs
{
    public class MemberDto
    {
        public Guid MemberId { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsPremiumMember { get; set; }
        public int MaxBorrowedBooks { get; set; }
    }

    public class RegisterMemberDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsPremiumMember { get; set; } = false;
    }
}
