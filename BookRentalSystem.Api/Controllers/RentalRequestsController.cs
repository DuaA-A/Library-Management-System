using System.Security.Claims;
using BusinessLayer.DTOs.Requests;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookRentalSystem.Api.Controllers
{
    [ApiController]
    [Route("api/rental-requests")]
    [Authorize]
    public class RentalRequestsController : ControllerBase
    {
        private readonly RentalRequestService _rentalService;
        private readonly MemberService _memberService;

        public RentalRequestsController(RentalRequestService rentalService, MemberService memberService)
        {
            _rentalService = rentalService;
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

        [Authorize(Roles = "user")]
        [HttpPost]
        public IActionResult RequestRental([FromBody] CreateRentalRequest request)
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
                return Unauthorized(new { Message = "Authenticated member profile not found. Please log in as a registered user." });

            var result = _rentalService.RequestRental(memberId.Value, request.BookId);
            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(result.Request);
        }

        [Authorize(Roles = "user")]
        [HttpGet("my-requests")]
        public IActionResult GetMyRequests()
        {
            var memberId = GetCurrentMemberId();
            if (memberId == null)
                return Unauthorized(new { Message = "Authenticated member profile not found." });

            var requests = _rentalService.GetUserRentalRequests(memberId.Value);
            return Ok(requests);
        }

        [Authorize(Roles = "admin")]
        [HttpGet("pending")]
        public IActionResult GetPendingRequests()
        {
            var pending = _rentalService.GetPendingRequests();
            return Ok(pending);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:guid}/approve")]
        public IActionResult Approve(Guid id)
        {
            var result = _rentalService.ApproveRentalRequest(id);
            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:guid}/reject")]
        public IActionResult Reject(Guid id)
        {
            var result = _rentalService.RejectRentalRequest(id);
            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }
    }
}
