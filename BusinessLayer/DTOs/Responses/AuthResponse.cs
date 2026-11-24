using System;
using System.Collections.Generic;

namespace BusinessLayer.DTOs.Responses
{
    public class AuthResponse
    {
        public bool Success { get; set; } 
        public string Message { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public Guid? UserId { get; set; }
        public Guid? MembershipId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
