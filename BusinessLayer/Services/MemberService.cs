using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.Repositories;
using DataAccessLayer.Entitiies;

namespace BusinessLayer.Services{
    public class MemberService{
        private MemberRepository _memberRepo;

        public MemberService(MemberRepository memberRepo){
            _memberRepo = memberRepo;
        }

        public void AddMember(Member member){
            if(member == null)
                throw new ArgumentNullException(nameof(member), "Member cannot be null.");
            if (string.IsNullOrWhiteSpace(member.Name))
                throw new ArgumentException("Member name cannot be empty.", nameof(member.Name));
            if(member.isPremiumMember)
                member.maxBorrowedBooks = 5;
            else
                member.maxBorrowedBooks = 3;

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
