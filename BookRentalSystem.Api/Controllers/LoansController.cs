using System.Security.Claims;
using BusinessLayer.DTOs.Responses;
using BusinessLayer.Services;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookRentalSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly LoanRepository _loanRepo;
        private readonly LoanService _loanService;
        private readonly MemberService _memberService;

        public LoansController(LoanRepository loanRepo, LoanService loanService, MemberService memberService)
        {
            _loanRepo = loanRepo;
            _loanService = loanService;
            _memberService = memberService;
        }

        private Guid? GetCurrentMemberId()
        {
            var memberIdClaim = User.FindFirst("MemberId")?.Value;
            if (Guid.TryParse(memberIdClaim, out var memberId))
                return memberId;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdClaim, out var userId))
            {
                var member = _memberService.GetMemberByUserId(userId);
                return member?.MemberId;
            }

            return null;
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public IActionResult GetAllLoans()
        {
            var loans = _loanRepo.GetAllLoans()
                .Select(l => new LoanResponse
                {
                    LoanId = l.LoanId,
                    BookId = l.BookId,
                    BookTitle = l.Book?.Title ?? "Unknown",
                    BookIsbn = l.Book?.ISBN ?? string.Empty,
                    MemberId = l.MemberId,
                    MemberName = l.Member?.User?.FullName ?? "Member",
                    LoanDate = l.LoanDate,
                    DueDate = l.DueDate,
                    ActualReturnDate = l.ActualReturnDate,
                    Status = l.Status
                });

            return Ok(loans);
        }

        [Authorize(Roles = "user")]
        [HttpGet("my-loans")]
        public IActionResult GetMyLoans()
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
                return Unauthorized(new { Message = "Authenticated member profile not found." });

            var loans = _loanService.GetActiveLoans(memberId.Value)
                .Select(l => new LoanResponse
                {
                    LoanId = l.LoanId,
                    BookId = l.BookId,
                    BookTitle = l.Book?.Title ?? "Unknown",
                    BookIsbn = l.Book?.ISBN ?? string.Empty,
                    MemberId = l.MemberId,
                    MemberName = l.Member?.User?.FullName ?? "Member",
                    LoanDate = l.LoanDate,
                    DueDate = l.DueDate,
                    ActualReturnDate = l.ActualReturnDate,
                    Status = l.Status
                });

            return Ok(loans);
        }

        [HttpPost("return")]
        public IActionResult ReturnBook([FromQuery] string isbn)
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
                return Unauthorized(new { Message = "Authenticated member profile not found." });

            var message = _loanService.ReturnBook(isbn, memberId.Value);
            return Ok(new { Message = message });
        }
    }
}
