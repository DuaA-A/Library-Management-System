using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Entitiies.Enums;
using DataAccessLayer.Repositories;
using BusinessLayer.DTOs.Requests;
using BusinessLayer.DTOs.Responses;
namespace BusinessLayer.Services{
    public class RentalRequestService{
        private readonly RentalRequestRepository _rentalRepo;
        private readonly BookRepository _bookRepo;
        private readonly MemberRepository _memberRepo;
        private readonly LoanRepository _loanRepo;

        public RentalRequestService(
            RentalRequestRepository rentalRepo,
            BookRepository bookRepo,
            MemberRepository memberRepo,
            LoanRepository loanRepo){

            _rentalRepo = rentalRepo;
            _bookRepo = bookRepo;
            _memberRepo = memberRepo;
            _loanRepo = loanRepo;
        }

        public (bool Success, string Message, RentalRequestResponse? Request) RequestRental(Guid memberId, Guid bookId){
            var member = _memberRepo.GetMemberById(memberId);
            if (member == null)
                return (false, "member profile not found", null);

            var book = _bookRepo.GetBookById(bookId);
            if (book == null)
                return (false, "book not found", null);

            if (book.AvailableCopies <= 0)
                return (false, "no copies are currently available", null);

            if (_rentalRepo.HasPendingRequest(memberId, bookId))
                return (false, "you already have a pending rental request for this book", null);

            int activeLoans = _loanRepo.GetActiveLoansByMemberId(memberId).Count;
            if (activeLoans >= member.MaxBorrowedBooks)
                return (false, $"uou have reached your maximum borrowing limit of {member.MaxBorrowedBooks} books", null);

            var rentalRequest = new RentalRequest{
                RentalRequestId = Guid.NewGuid(),
                BookId = bookId,
                MemberId = memberId,
                RequestDate = DateTime.UtcNow,
                Status = RentalStatus.Pending
            };

            bool added = _rentalRepo.AddRentalRequest(rentalRequest);
            if (!added)
                return (false, "failed to submit rental request", null);

            var dto = new RentalRequestResponse{
                RentalRequestId = rentalRequest.RentalRequestId,
                BookId = book.BookId,
                BookTitle = book.Title,
                BookAuthor = book.Author,
                BookIsbn = book.ISBN,
                MemberId = member.MemberId,
                MemberName = member.User?.FullName ?? "member",
                RequestDate = rentalRequest.RequestDate,
                Status = rentalRequest.Status
            };

            return (true, "rental request submitted successfully", dto);
        }

        public List<RentalRequestResponse> GetPendingRequests(){
            var pending = _rentalRepo.GetPendingRequests();
            return pending.Select(r => new RentalRequestResponse{
                RentalRequestId = r.RentalRequestId,
                BookId = r.BookId,
                BookTitle = r.Book?.Title ?? "unknown book",
                BookAuthor = r.Book?.Author ?? "unknown author",
                BookIsbn = r.Book?.ISBN ?? string.Empty,
                MemberId = r.MemberId,
                MemberName = r.Member?.User?.FullName ?? "unknown member",
                RequestDate = r.RequestDate,
                ReviewedAt = r.ReviewedAt,
                Status = r.Status
            }).ToList();
        }

        public (bool Success, string Message) ApproveRentalRequest(Guid requestId){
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

            var loan = new Loan {
                LoanId = Guid.NewGuid(),
                BookId = request.BookId,
                MemberId = request.MemberId,
                LoanDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14),
                Status = LoanStatus.Active
            };
            _loanRepo.AddLoan(loan);

            return (true, $"rental request approved. loan created until {loan.DueDate:yyyy-MM-dd}.");
        }

        public (bool Success, string Message) RejectRentalRequest(Guid requestId){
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

        public List<RentalRequestResponse> GetUserRentalRequests(Guid memberId){
            var requests = _rentalRepo.GetByMemberId(memberId);
            return requests.Select(r => new RentalRequestResponse {
                RentalRequestId = r.RentalRequestId,
                BookId = r.BookId,
                BookTitle = r.Book?.Title ?? "unknown Book",
                BookAuthor = r.Book?.Author ?? "unknown Author",
                BookIsbn = r.Book?.ISBN ?? string.Empty,
                MemberId = r.MemberId,
                MemberName = r.Member?.User?.FullName ?? "member",
                RequestDate = r.RequestDate,
                ReviewedAt = r.ReviewedAt,
                Status = r.Status
            }).ToList();
        }
    }
}
