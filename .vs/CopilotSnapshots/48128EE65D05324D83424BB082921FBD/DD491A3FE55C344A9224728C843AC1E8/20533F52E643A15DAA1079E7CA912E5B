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
            if(member == null)
                throw new ArgumentNullException(nameof(member), "Member cannot be null.");
            if (string.IsNullOrWhiteSpace(member.Name))
                throw new ArgumentException("Member name cannot be empty.", nameof(member.Name));
            _memberRepo.AddMember(member);
        }

        public List<Member> GetAllMembers(){
            return _memberRepo.GetAllMembers();
        }

        public Member? GetMemberById(Guid memberId){
            if(memberId == Guid.Empty)
                throw new ArgumentException("Member ID cannot be empty.", nameof(memberId));
            return _memberRepo.GetMemberById(memberId);
        }

    }
}
