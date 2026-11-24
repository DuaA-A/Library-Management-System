using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Entitiies
{
    public class ApplicationUser : IdentityUser<Guid> 
    {
        public string FullName { get; set; } = string.Empty;
        public Membership? Membership { get; set; }
        public ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
