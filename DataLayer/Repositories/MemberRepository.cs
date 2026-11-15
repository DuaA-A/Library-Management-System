using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class MemberRepository
    {
        private readonly LibraryDbContext _context;

        public MemberRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public bool AddMember(Member member)
        {
            if (member == null) return false;

            try
            {
                _context.Members.Add(member);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Member> GetAllMembers()
        {
            return _context.Members
                .Include(m => m.User)
                .AsNoTracking()
                .ToList();
        }

        public Member? GetMemberById(Guid memberId)
        {
            return _context.Members
                .Include(m => m.User)
                .FirstOrDefault(m => m.MemberId == memberId);
        }

        public Member? GetByUserId(Guid userId)
        {
            return _context.Members
                .Include(m => m.User)
                .FirstOrDefault(m => m.UserId == userId);
        }

        public bool UpdateMember(Member member)
        {
            if (member == null) return false;

            try
            {
                _context.Members.Update(member);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
