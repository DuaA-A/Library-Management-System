using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessLayer.DTOs;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BusinessLayer.Services
{
    public class IdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly MemberRepository _memberRepo;
        private readonly LibraryDbContext _context;

        public const string AdminRole = "Admin";
        public const string UserRole = "User";

        public IdentityService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            MemberRepository memberRepo,
            LibraryDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _memberRepo = memberRepo;
            _context = context;
        }

        // US-0: Seed default roles and exactly 1 admin user
        public async Task SeedAdminAndRolesAsync(string adminEmail = "admin@library.com", string adminPassword = "AdminPassword123!", string adminFullName = "System Super Admin")
        {
            if (!await _roleManager.RoleExistsAsync(AdminRole))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(AdminRole));
            }

            if (!await _roleManager.RoleExistsAsync(UserRole))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(UserRole));
            }

            // Only 1 admin user is seeded
            var existingAdmins = await _userManager.GetUsersInRoleAsync(AdminRole);
            if (existingAdmins.Count == 0)
            {
                var adminUser = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = adminFullName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(adminUser, AdminRole);

                    // Create member profile for admin as well
                    var member = new Member(isPremiumMember: true)
                    {
                        UserId = adminUser.Id,
                        MaxBorrowedBooks = 10
                    };
                    _memberRepo.AddMember(member);
                }
            }
        }

        // US-0: User Can Register (Creates standard User and Member profile)
        public async Task<AuthResponseDto> RegisterUserAsync(RegisterMemberDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                return new AuthResponseDto { Success = false, Message = "Full Name is required." };

            if (string.IsNullOrWhiteSpace(dto.Email))
                return new AuthResponseDto { Success = false, Message = "Email is required." };

            if (string.IsNullOrWhiteSpace(dto.Password))
                return new AuthResponseDto { Success = false, Message = "Password is required." };

            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return new AuthResponseDto { Success = false, Message = $"A user with email '{dto.Email}' already exists." };

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = dto.Email.Trim(),
                Email = dto.Email.Trim(),
                FullName = dto.FullName.Trim()
            };

            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                string errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return new AuthResponseDto { Success = false, Message = $"Registration failed: {errors}" };
            }

            // Regular user role
            if (!await _roleManager.RoleExistsAsync(UserRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(UserRole));

            await _userManager.AddToRoleAsync(user, UserRole);

            // Create linked member profile
            var member = new Member(dto.IsPremiumMember)
            {
                UserId = user.Id,
                MaxBorrowedBooks = dto.IsPremiumMember ? 5 : 3
            };

            _memberRepo.AddMember(member);

            return new AuthResponseDto
            {
                Success = true,
                Message = "User registered successfully.",
                UserId = user.Id,
                MemberId = member.MemberId,
                FullName = user.FullName,
                Email = user.Email,
                Roles = new List<string> { UserRole }
            };
        }

        // US-0: Admin Users cannot register, only super admin / existing admin can add new admin
        public async Task<AuthResponseDto> CreateAdminAsync(CreateAdminDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                return new AuthResponseDto { Success = false, Message = "Full Name is required." };

            if (string.IsNullOrWhiteSpace(dto.Email))
                return new AuthResponseDto { Success = false, Message = "Email is required." };

            if (string.IsNullOrWhiteSpace(dto.Password))
                return new AuthResponseDto { Success = false, Message = "Password is required." };

            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return new AuthResponseDto { Success = false, Message = $"User with email '{dto.Email}' already exists." };

            var adminUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = dto.Email.Trim(),
                Email = dto.Email.Trim(),
                FullName = dto.FullName.Trim(),
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(adminUser, dto.Password);
            if (!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponseDto { Success = false, Message = $"Failed to create admin: {errors}" };
            }

            if (!await _roleManager.RoleExistsAsync(AdminRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(AdminRole));

            await _userManager.AddToRoleAsync(adminUser, AdminRole);

            var member = new Member(isPremiumMember: true)
            {
                UserId = adminUser.Id,
                MaxBorrowedBooks = 10
            };
            _memberRepo.AddMember(member);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Admin created successfully.",
                UserId = adminUser.Id,
                MemberId = member.MemberId,
                FullName = adminUser.FullName,
                Email = adminUser.Email,
                Roles = new List<string> { AdminRole }
            };
        }

        // US-0: User Can Login
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return new AuthResponseDto { Success = false, Message = "Email and Password are required." };

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return new AuthResponseDto { Success = false, Message = "Invalid credentials." };

            bool passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid)
                return new AuthResponseDto { Success = false, Message = "Invalid credentials." };

            var roles = await _userManager.GetRolesAsync(user);
            var member = _memberRepo.GetByUserId(user.Id);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful.",
                UserId = user.Id,
                MemberId = member?.MemberId,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Roles = roles
            };
        }
    }
}
