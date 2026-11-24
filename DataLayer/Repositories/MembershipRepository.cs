using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class MembershipRepository
    {
        private readonly LibraryDbContext _context;

        public MembershipRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public bool AddMembership(Membership membership)
        {
            if (membership == null) return false;

            try
            {
                _context.Memberships.Add(membership);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Membership> GetAllMemberships()
        {
            return _context.Memberships
                .Include(m => m.User)
                .AsNoTracking()
                .ToList();
        }

        public Membership? GetById(Guid membershipId)
        {
            return _context.Memberships
                .Include(m => m.User)
                .FirstOrDefault(m => m.MembershipId == membershipId);
        }

        public Membership? GetByUserId(Guid userId)
        {
            return _context.Memberships
                .Include(m => m.User)
                .FirstOrDefault(m => m.UserId == userId);
        }

        public bool UpdateMembership(Membership membership)
        {
            if (membership == null) return false;

            try
            {
                _context.Memberships.Update(membership);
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
