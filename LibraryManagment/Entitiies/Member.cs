using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagment.Entitiies{
    public class Member{
        public Guid MemberId { get; private set; }
        public String Name { get; set; }
        public virtual int maxBorrowedBooks { get; set; }
        public bool isPremiumMember { get; set; } = false;
        public Member( String name, bool isPremiumMember){
            MemberId = Guid.NewGuid();
            Name = name;
            this.isPremiumMember = isPremiumMember; 
        }
    }
}
