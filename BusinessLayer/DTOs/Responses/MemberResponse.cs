using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLayer.DTOs.Responses
{
    public class MemberResponse
    {
        public Guid MemberId { get; set; }
        public Guid UserId { get; set; } 
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsPremiumMember { get; set; }
        public int MaxBorrowedBooks { get; set; }
    }
}
