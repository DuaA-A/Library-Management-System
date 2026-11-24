using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.Entitiies{
    public class Member{
        public Guid MemberId { get; private set; }
        public string Name { get; set; }
        public int maxBorrowedBooks { get; set; } 
        public bool isPremiumMember { get; set; } = false;

        public Member( String name, bool isPremiumMember){
            MemberId = Guid.NewGuid();
            Name = name;
            this.isPremiumMember = isPremiumMember;
        }
    }
}
