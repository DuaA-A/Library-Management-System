using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Entitiies{
    public class Member{
        public Guid MemberId { get; private set; }
        public int MaxBorrowedBooks { get; set; } 
        public bool IsPremiumMember { get; set; } = false;

        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
        public Member( bool isPremiumMember){
            MemberId = Guid.NewGuid();
            this.IsPremiumMember = isPremiumMember;
        }
    }
}
