using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLayer.DTOs;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Entitiies.Enums;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services
{
    public class RentalRequestService
    {
        private readonly RentalRequestRepository _rentalRepo;
        private readonly BookRepository _bookRepo;
        private readonly MemberRepository _memberRepo;
        private readonly LoanRepository _loanRepo;

        public RentalRequestService(
            RentalRequestRepository rentalRepo,
            BookRepository bookRepo,
            MemberRepository memberRepo,
            LoanRepository loanRepo)
        {
            _rentalRepo = rentalRepo;
            _bookRepo = bookRepo;
            _memberRepo = memberRepo;
            _loanRepo = loanRepo;
        }

        // US-2: User browses books and requests a rental
        public (bool Success, string Message, RentalRequestDto? Request) RequestRental(Guid memberId, Guid bookId)
        {
            var member = _memberRepo.GetMemberById(memberId);
            if (member == null)
                return (false, "Member profile not found.", null);

            var book = _bookRepo.GetBookById(bookId);
            if (book == null)
                return (false, "Book not found.", null);

            // "Request rental is disabled when no copies are available"
            if (book.AvailableCopies <= 0)
                return (false, "Cannot request rental: No copies are currently available.", null);

            // "User cannot submit a second pending request for the same book"
            if (_rentalRepo.HasPendingRequest(memberId, bookId))
                return (false, "You already have a pending rental request for this book.", null);

            // Check max borrowed books limit including active loans
            int activeLoans = _loanRepo.GetActiveLoansByMemberId(memberId).Count;
            if (activeLoans >= member.MaxBorrowedBooks)
                return (false, $"You have reached your maximum borrowing limit of {member.MaxBorrowedBooks} books.", null);

            var rentalRequest = new RentalRequest
            {
                RentalRequestId = Guid.NewGuid(),
                BookId = bookId,
                MemberId = memberId,
                RequestDate = DateTime.UtcNow,
                Status = RentalStatus.Pending
            };

            bool added = _rentalRepo.AddRentalRequest(rentalRequest);
            if (!added)
                return (false, "Failed to submit rental request.", null);

            var dto = new RentalRequestDto
            {
                RentalRequestId = rentalRequest.RentalRequestId,
                BookId = book.BookId,
                BookTitle = book.Title,
                BookAuthor = book.Author,
                BookIsbn = book.ISBN,
                MemberId = member.MemberId,
                MemberName = member.User?.FullName ?? "Member",
                RequestDate = rentalRequest.RequestDate,
                Status = rentalRequest.Status
            };

            return (true, "Rental request submitted successfully.", dto);
        }

        // US-3: Admin reviews pending requests
        public List<RentalRequestDto> GetPendingRequests()
        {
            var pending = _rentalRepo.GetPendingRequests();
            return pending.Select(r => new RentalRequestDto
            {
                RentalRequestId = r.RentalRequestId,
                BookId = r.BookId,
                BookTitle = r.Book?.Title ?? "Unknown Book",
                BookAuthor = r.Book?.Author ?? "Unknown Author",
                BookIsbn = r.Book?.ISBN ?? string.Empty,
                MemberId = r.MemberId,
                MemberName = r.Member?.User?.FullName ?? "Unknown Member",
                RequestDate = r.RequestDate,
                ReviewedAt = r.ReviewedAt,
                Status = r.Status
            }).ToList();
        }

        // US-3: Admin approves rental request
        public (bool Success, string Message) ApproveRentalRequest(Guid requestId)
        {
            var request = _rentalRepo.GetById(requestId);
            if (request == null)
                return (false, "Rental request not found.");

            if (request.Status != RentalStatus.Pending)
                return (false, $"Cannot approve: request is already {request.Status}.");

            var book = _bookRepo.GetBookById(request.BookId);
            if (book == null)
                return (false, "Associated book not found.");

            // US-3: "Approval is blocked if no copies remain"
            if (book.AvailableCopies <= 0)
                return (false, "Approval is blocked: No copies remain for this book.");

            // "Approving sets the status to Approved and reduces available copies by 1"
            request.Status = RentalStatus.Approved;
            request.ReviewedAt = DateTime.UtcNow;
            _rentalRepo.UpdateRentalRequest(request);

            book.AvailableCopies -= 1;
            _bookRepo.UpdateBook(book);

            // Create active loan for member (14 days)
            var loan = new Loan(request.BookId, request.MemberId, DateTime.UtcNow, DateTime.UtcNow.AddDays(14));
            _loanRepo.AddLoan(loan);

            return (true, $"Rental request approved. 1 copy allocated. Active loan created until {loan.DueDate:yyyy-MM-dd}.");
        }

        // US-3: Admin rejects rental request
        public (bool Success, string Message) RejectRentalRequest(Guid requestId)
        {
            var request = _rentalRepo.GetById(requestId);
            if (request == null)
                return (false, "Rental request not found.");

            if (request.Status != RentalStatus.Pending)
                return (false, $"Cannot reject: request is already {request.Status}.");

            // "Rejecting sets the status to Rejected and leaves copies unchanged"
            request.Status = RentalStatus.Rejected;
            request.ReviewedAt = DateTime.UtcNow;
            _rentalRepo.UpdateRentalRequest(request);

            return (true, "Rental request rejected. Available copies remain unchanged.");
        }

        // US-4: User views rental request status
        public List<RentalRequestDto> GetUserRentalRequests(Guid memberId)
        {
            var requests = _rentalRepo.GetByMemberId(memberId);
            return requests.Select(r => new RentalRequestDto
            {
                RentalRequestId = r.RentalRequestId,
                BookId = r.BookId,
                BookTitle = r.Book?.Title ?? "Unknown Book",
                BookAuthor = r.Book?.Author ?? "Unknown Author",
                BookIsbn = r.Book?.ISBN ?? string.Empty,
                MemberId = r.MemberId,
                MemberName = r.Member?.User?.FullName ?? "Member",
                RequestDate = r.RequestDate,
                ReviewedAt = r.ReviewedAt,
                Status = r.Status
            }).ToList();
        }
    }
}
