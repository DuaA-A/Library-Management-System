using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using LibraryManagment.Entitiies;

namespace LibraryManagment.Repositories{
    public class MemberRepository{
        private List<Member> members = new List<Member>();

        public void AddMember(Member member){
            members.Add(member);
        }

        public List<Member> GetAllMembers(){
            return members;
        }

        public Member? GetMemberById(Guid memberId) { // added ? so if the member is not found
            return members.Find(m => m.MemberId == memberId);

        }
    }

}