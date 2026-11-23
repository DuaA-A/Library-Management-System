using System;
using System.Collections.Generic;
using DataAccessLayer.Repositories;
using DataAccessLayer.Entitiies;
using BusinessLayer.DTOs.Requests;
using BusinessLayer.DTOs.Responses;
namespace BusinessLayer.Services{
    public class MemberService{
        private readonly MemberRepository _memberRepo;

        public MemberService(MemberRepository memberRepo){
            _memberRepo = memberRepo;
        }

        public void AddMember(Member member){
            if (member == null)
                throw new ArgumentNullException(nameof(member), "member cannot be null");

            if (member.IsPremiumMember)
                member.MaxBorrowedBooks = 5;
            else
                member.MaxBorrowedBooks = 3;

            bool added = _memberRepo.AddMember(member);
            if (!added)
                throw new InvalidOperationException("failed to register member");
        }

        public Member CreateMemberForUser(Guid userId, bool isPremiumMember){
            var member = new Member {
                MemberId = Guid.NewGuid(),
                UserId = userId,
                IsPremiumMember = isPremiumMember,
                MaxBorrowedBooks = isPremiumMember ? 5 : 3
            };

            bool added = _memberRepo.AddMember(member);
            if (!added)
                throw new InvalidOperationException("failed to create member profile");

            return member;
        }

        public List<Member> GetAllMembers(){
            return _memberRepo.GetAllMembers();// add valifation
        }

        public Member? GetMemberById(Guid memberId){
            if (memberId == Guid.Empty)
                throw new ArgumentException("member id cannot be empty", nameof(memberId));

            return _memberRepo.GetMemberById(memberId);
        }

        public Member? GetMemberByUserId(Guid userId){
            if (userId == Guid.Empty)
                throw new ArgumentException("user id cannot be empty", nameof(userId));

            return _memberRepo.GetByUserId(userId);
        }
    }
}
