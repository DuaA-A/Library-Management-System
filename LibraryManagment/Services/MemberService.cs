using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagment.Repositories;
using LibraryManagment.Entitiies;

namespace LibraryManagment.Services{
    internal class MemberService{
        private MemberRepository _memberRepo;

        public MemberService(MemberRepository memberRepo){
            _memberRepo = memberRepo;
        }

        public void AddMember(Member member){
            _memberRepo.AddMember(member);
        }

        public List<Member> GetAllMembers(){
            return _memberRepo.GetAllMembers();
        }

        public Member? GetMemberById(Guid memberId){
            return _memberRepo.GetMemberById(memberId);
        }

    }
}
