using System;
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

        public RentalRequestsController(RentalRequestService rentalService)
        {
            _rentalService = rentalService;
        }

        private Guid? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdClaim, out var userId))
                return userId;

            return null;
        }

        [Authorize(Roles = "user")]
        [HttpPost]
        public IActionResult RequestRental([FromBody] CreateRentalRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { Message = "User identity not found in token. Please log in again." });

            var result = _rentalService.RequestRental(userId.Value, request.BookId);
            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(result.Request);
        }

        [Authorize(Roles = "user")]
        [HttpGet("my-requests")]
        public IActionResult GetMyRequests()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized(new { Message = "User identity not found in token." });

            var requests = _rentalService.GetUserRentalRequests(userId.Value);
            return Ok(requests);
        }

        [Authorize(Roles = "admin,SuperAdmin")]
        [HttpGet("pending")]
        public IActionResult GetPendingRequests()
        {
            var pending = _rentalService.GetPendingRequests();
            return Ok(pending);
        }

        [Authorize(Roles = "admin,SuperAdmin")]
        [HttpPut("{id:guid}/approve")]
        public IActionResult Approve(Guid id)
        {
            var result = _rentalService.ApproveRentalRequest(id);
            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        [Authorize(Roles = "admin,SuperAdmin")]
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
