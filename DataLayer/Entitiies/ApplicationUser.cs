using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Entitiies{
    public class ApplicationUser : IdentityUser<Guid> 
    {
        public string FullName { get; set; } = string.Empty;
        public Member? MemberProfile { get; set; }
    }
}
