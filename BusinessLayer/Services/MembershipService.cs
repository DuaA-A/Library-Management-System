using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Repositories;
using DataAccessLayer.Entitiies;
using BusinessLayer.DTOs.Responses;

namespace BusinessLayer.Services
{
    public class MembershipService
    {
        private readonly MembershipRepository _membershipRepo;

        public MembershipService(MembershipRepository membershipRepo)
        {
            _membershipRepo = membershipRepo;
        }

        public Membership CreateMembershipForUser(Guid userId, bool isPremiumMember)
        {
            var membership = new Membership
            {
                MembershipId = Guid.NewGuid(),
                UserId = userId,
                IsPremiumMember = isPremiumMember,
                MaxBorrowedBooks = isPremiumMember ? 5 : 3,
                CreatedAt = DateTime.UtcNow
            };

            bool added = _membershipRepo.AddMembership(membership);
            if (!added)
                throw new InvalidOperationException("failed to create membership");

            return membership;
        }

        public List<MembershipResponse> GetAllMemberships()
        {
            return _membershipRepo.GetAllMemberships().Select(m => new MembershipResponse
            {
                MembershipId = m.MembershipId,
                UserId = m.UserId,
                FullName = m.User?.FullName ?? string.Empty,
                Email = m.User?.Email ?? string.Empty,
                IsPremiumMember = m.IsPremiumMember,
                MaxBorrowedBooks = m.MaxBorrowedBooks,
                CreatedAt = m.CreatedAt
            }).ToList();
        }

        public Membership? GetMembershipById(Guid membershipId)
        {
            if (membershipId == Guid.Empty)
                throw new ArgumentException("membership id cannot be empty", nameof(membershipId));

            return _membershipRepo.GetById(membershipId);
        }

        public Membership? GetMembershipByUserId(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("user id cannot be empty", nameof(userId));

            return _membershipRepo.GetByUserId(userId);
        }
    }
}
