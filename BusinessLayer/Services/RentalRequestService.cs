using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Entitiies.Enums;
using DataAccessLayer.Repositories;
using BusinessLayer.DTOs.Responses;

namespace BusinessLayer.Services
{
    public class RentalRequestService
    {
        private readonly RentalRequestRepository _rentalRepo;
        private readonly BookRepository _bookRepo;
        private readonly MembershipRepository _membershipRepo;
        private readonly LoanRepository _loanRepo;

        public RentalRequestService(
            RentalRequestRepository rentalRepo,
            BookRepository bookRepo,
            MembershipRepository membershipRepo,
            LoanRepository loanRepo)
        {
            _rentalRepo = rentalRepo;
            _bookRepo = bookRepo;
            _membershipRepo = membershipRepo;
            _loanRepo = loanRepo;
        }

        public (bool Success, string Message, RentalRequestResponse? Request) RequestRental(Guid userId, Guid bookId)
        {
            var membership = _membershipRepo.GetByUserId(userId);
            if (membership == null)
                return (false, "user does not have an active membership profile. Only registered members can request books.", null);

            var book = _bookRepo.GetBookById(bookId);
            if (book == null)
                return (false, "book not found", null);

            if (book.AvailableCopies <= 0)
                return (false, "no copies are currently available", null);

            if (_rentalRepo.HasPendingRequest(userId, bookId))
                return (false, "you already have a pending rental request for this book", null);

            int activeLoans = _loanRepo.GetActiveLoansByUserId(userId).Count;
            if (activeLoans >= membership.MaxBorrowedBooks)
                return (false, $"you have reached your maximum borrowing limit of {membership.MaxBorrowedBooks} books", null);

            var rentalRequest = new RentalRequest
            {
                RentalRequestId = Guid.NewGuid(),
                BookId = bookId,
                UserId = userId,
                RequestDate = DateTime.UtcNow,
                Status = RentalStatus.Pending
            };

            bool added = _rentalRepo.AddRentalRequest(rentalRequest);
            if (!added)
                return (false, "failed to submit rental request", null);

            var dto = new RentalRequestResponse
            {
                RentalRequestId = rentalRequest.RentalRequestId,
                BookId = book.BookId,
                BookTitle = book.Title,
                BookAuthor = book.Author,
                BookIsbn = book.ISBN,
                UserId = userId,
                UserFullName = membership.User?.FullName ?? "Member",
                UserEmail = membership.User?.Email ?? string.Empty,
                RequestDate = rentalRequest.RequestDate,
                Status = rentalRequest.Status
            };

            return (true, "rental request submitted successfully", dto);
        }

        public List<RentalRequestResponse> GetPendingRequests()
        {
            var pending = _rentalRepo.GetPendingRequests();
            return pending.Select(r => new RentalRequestResponse
            {
                RentalRequestId = r.RentalRequestId,
                BookId = r.BookId,
                BookTitle = r.Book?.Title ?? "unknown book",
                BookAuthor = r.Book?.Author ?? "unknown author",
                BookIsbn = r.Book?.ISBN ?? string.Empty,
                UserId = r.UserId,
                UserFullName = r.User?.FullName ?? "unknown user",
                UserEmail = r.User?.Email ?? string.Empty,
                RequestDate = r.RequestDate,
                ReviewedAt = r.ReviewedAt,
                Status = r.Status
            }).ToList();
        }

        public (bool Success, string Message) ApproveRentalRequest(Guid requestId)
        {
            var request = _rentalRepo.GetById(requestId);
            if (request == null)
                return (false, "rental request not found");

            if (request.Status != RentalStatus.Pending)
                return (false, $"cannot approve.. request is already {request.Status}.");

            var book = _bookRepo.GetBookById(request.BookId);
            if (book == null)
                return (false, "associated book not found");

            if (book.AvailableCopies <= 0)
                return (false, "approval is blocked.. no copies remain for this book");

            request.Status = RentalStatus.Approved;
            request.ReviewedAt = DateTime.UtcNow;
            _rentalRepo.UpdateRentalRequest(request);

            book.AvailableCopies -= 1;
            _bookRepo.UpdateBook(book);

            var loan = new Loan
            {
                LoanId = Guid.NewGuid(),
                BookId = request.BookId,
                UserId = request.UserId,
                LoanDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14),
                Status = LoanStatus.Active
            };
            _loanRepo.AddLoan(loan);

            return (true, $"rental request approved. loan created until {loan.DueDate:yyyy-MM-dd}.");
        }

        public (bool Success, string Message) RejectRentalRequest(Guid requestId)
        {
            var request = _rentalRepo.GetById(requestId);
            if (request == null)
                return (false, "rental request not found");

            if (request.Status != RentalStatus.Pending)
                return (false, $"cannot reject.. request is already {request.Status}.");

            request.Status = RentalStatus.Rejected;
            request.ReviewedAt = DateTime.UtcNow;
            _rentalRepo.UpdateRentalRequest(request);

            return (true, "rental request rejected.. available copies remain unchanged");
        }

        public List<RentalRequestResponse> GetUserRentalRequests(Guid userId)
        {
            var requests = _rentalRepo.GetByUserId(userId);
            return requests.Select(r => new RentalRequestResponse
            {
                RentalRequestId = r.RentalRequestId,
                BookId = r.BookId,
                BookTitle = r.Book?.Title ?? "unknown Book",
                BookAuthor = r.Book?.Author ?? "unknown Author",
                BookIsbn = r.Book?.ISBN ?? string.Empty,
                UserId = r.UserId,
                UserFullName = r.User?.FullName ?? "Member",
                UserEmail = r.User?.Email ?? string.Empty,
                RequestDate = r.RequestDate,
                ReviewedAt = r.ReviewedAt,
                Status = r.Status
            }).ToList();
        }
    }
}
