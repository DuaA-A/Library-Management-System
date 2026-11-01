using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagment.Entitiies{
    public class Member{
        public Guid MemberId { get; private set; } = Guid.NewGuid();
        public String Name { get; set; }
        public virtual int maxBorrowedBooks => 3; 
        public Member( String name){
            Name = name;
        }
    }
}
