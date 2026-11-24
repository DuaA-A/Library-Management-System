using System;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookRentalSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MembershipsController : ControllerBase
    {
        private readonly MembershipService _membershipService;

        public MembershipsController(MembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [Authorize(Roles = "admin,SuperAdmin")]
        [HttpGet]
        public IActionResult GetAllMemberships()
        {
            var memberships = _membershipService.GetAllMemberships();
            return Ok(memberships);
        }

        [Authorize(Roles = "admin,SuperAdmin")]
        [HttpGet("user/{userId:guid}")]
        public IActionResult GetMembershipByUserId(Guid userId)
        {
            var membership = _membershipService.GetMembershipByUserId(userId);
            if (membership == null)
                return NotFound(new { Message = "No active membership found for this user." });

            return Ok(membership);
        }
    }
}
