using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Entitiies.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class RentalRequestRepository
    {
        private readonly LibraryDbContext _context;

        public RentalRequestRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public bool AddRentalRequest(RentalRequest request)
        {
            if (request == null) return false;

            try
            {
                _context.RentalRequests.Add(request);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public RentalRequest? GetById(Guid requestId)
        {
            if (requestId == Guid.Empty) return null;

            return _context.RentalRequests
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefault(r => r.RentalRequestId == requestId);
        }

        public List<RentalRequest> GetAll(RentalStatus? status = null)
        {
            var query = _context.RentalRequests
                .Include(r => r.Book)
                .Include(r => r.User)
                .AsNoTracking();

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            return query.OrderByDescending(r => r.RequestDate).ToList();
        }

        public List<RentalRequest> GetPendingRequests()
        {
            return GetAll(RentalStatus.Pending);
        }

        public bool HasPendingRequest(Guid userId, Guid bookId)
        {
            return _context.RentalRequests
                .Any(r => r.UserId == userId && r.BookId == bookId && r.Status == RentalStatus.Pending);
        }

        public List<RentalRequest> GetByUserId(Guid userId)
        {
            return _context.RentalRequests
                .Include(r => r.Book)
                .Include(r => r.User)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RequestDate)
                .AsNoTracking()
                .ToList();
        }

        public bool UpdateRentalRequest(RentalRequest request)
        {
            if (request == null) return false;
            try
            {
                _context.RentalRequests.Update(request);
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
