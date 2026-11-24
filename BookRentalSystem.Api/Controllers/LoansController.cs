using System;
using System.Linq;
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

        public LoansController(LoanRepository loanRepo, LoanService loanService)
        {
            _loanRepo = loanRepo;
            _loanService = loanService;
        }

        private Guid? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdClaim, out var userId))
                return userId;

            return null;
        }

        [Authorize(Roles = "admin,SuperAdmin")]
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
                    UserId = l.UserId,
                    UserFullName = l.User?.FullName ?? "Member",
                    UserEmail = l.User?.Email ?? string.Empty,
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
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { Message = "User identity not found in token." });

            var loans = _loanService.GetActiveLoans(userId.Value)
                .Select(l => new LoanResponse
                {
                    LoanId = l.LoanId,
                    BookId = l.BookId,
                    BookTitle = l.Book?.Title ?? "Unknown",
                    BookIsbn = l.Book?.ISBN ?? string.Empty,
                    UserId = l.UserId,
                    UserFullName = l.User?.FullName ?? "Member",
                    UserEmail = l.User?.Email ?? string.Empty,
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
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { Message = "User identity not found in token." });

            var message = _loanService.ReturnBook(isbn, userId.Value);
            return Ok(new { Message = message });
        }
    }
}
