using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessLayer.DTOs.Requests;
using BusinessLayer.DTOs.Responses;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace BusinessLayer.Services {
    public class IdentityService {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly MembershipRepository _membershipRepo;
        private readonly LibraryDbContext _context;
        private readonly IConfiguration _configuration;
    
        public const string SuperAdminRole = "SuperAdmin";
        public const string AdminRole = "admin";
        public const string UserRole = "user";

        public IdentityService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            MembershipRepository membershipRepo,
            LibraryDbContext context,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _membershipRepo = membershipRepo;
            _context = context;
            _configuration = configuration;
        }

        public async Task SeedAdminAndRolesAsync(string adminEmail = "admin@library.com", string adminPassword = "AdminPassword123!", string adminFullName = "System Super Admin"){
            if (!await _roleManager.RoleExistsAsync(SuperAdminRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(SuperAdminRole));

            if (!await _roleManager.RoleExistsAsync(AdminRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(AdminRole));

            if (!await _roleManager.RoleExistsAsync(UserRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(UserRole));

            var adminUser = await _userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null) {
                adminUser = new ApplicationUser {
                    Id = Guid.NewGuid(),
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = adminFullName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(adminUser, adminPassword);
            }

            if (adminUser != null) {
                if (!await _userManager.IsInRoleAsync(adminUser, SuperAdminRole))
                    await _userManager.AddToRoleAsync(adminUser, SuperAdminRole);

                if (!await _userManager.IsInRoleAsync(adminUser, AdminRole))
                    await _userManager.AddToRoleAsync(adminUser, AdminRole);
            }
        }

        public async Task<AuthResponse> RegisterUserAsync(RegisterMemberRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                return new AuthResponse { Success = false, Message = "full name is required" };

            if (string.IsNullOrWhiteSpace(dto.Email))
                return new AuthResponse { Success = false, Message = "email is required" };

            if (string.IsNullOrWhiteSpace(dto.Password))
                return new AuthResponse { Success = false, Message = "password is required" };

            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return new AuthResponse { Success = false, Message = $"user with email '{dto.Email}' already exists" };

            var user = new ApplicationUser {
                Id = Guid.NewGuid(),
                UserName = dto.Email.Trim(),
                Email = dto.Email.Trim(),
                FullName = dto.FullName.Trim()
            };

            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded) {
                string errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return new AuthResponse { Success = false, Message = $"registration failed: {errors}" };
            }
            
            if (!await _roleManager.RoleExistsAsync(UserRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(UserRole));

            await _userManager.AddToRoleAsync(user, UserRole);

            var membership = new Membership {
                MembershipId = Guid.NewGuid(),
                UserId = user.Id,
                IsPremiumMember = dto.IsPremiumMember,
                MaxBorrowedBooks = dto.IsPremiumMember ? 5 : 3,
                CreatedAt = DateTime.UtcNow
            };

            _membershipRepo.AddMembership(membership);

            return new AuthResponse {
                Success = true,
                Message = "user registered successfully",
                UserId = user.Id,
                MembershipId = membership.MembershipId,
                FullName = user.FullName,
                Email = user.Email,
                Roles = new List<string> { UserRole }
            };
        }

        public async Task<AuthResponse> CreateAdminAsync(CreateAdminRequest dto){
            if (string.IsNullOrWhiteSpace(dto.FullName))
                return new AuthResponse { Success = false, Message = "full name is required" };

            if (string.IsNullOrWhiteSpace(dto.Email))
                return new AuthResponse { Success = false, Message = "email is required" };

            if (string.IsNullOrWhiteSpace(dto.Password))
                return new AuthResponse { Success = false, Message = "password is required" };

            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return new AuthResponse { Success = false, Message = $"user with email '{dto.Email}' already exists" };

            var adminUser = new ApplicationUser{
                Id = Guid.NewGuid(),
                UserName = dto.Email.Trim(),
                Email = dto.Email.Trim(),
                FullName = dto.FullName.Trim(),
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(adminUser, dto.Password);
            if (!result.Succeeded){
                string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthResponse { Success = false, Message = $"failed to create admin: {errors}" };
            }

            if (!await _roleManager.RoleExistsAsync(AdminRole))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(AdminRole));

            await _userManager.AddToRoleAsync(adminUser, AdminRole);

            return new AuthResponse{
                Success = true,
                Message = "admin created successfully",
                UserId = adminUser.Id,
                MembershipId = null,
                FullName = adminUser.FullName,
                Email = adminUser.Email,
                Roles = new List<string> { AdminRole }
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest dto) {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return new AuthResponse { Success = false, Message = "email and password are required" };

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return new AuthResponse { Success = false, Message = "invalid credentials" };

            bool passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid)
                return new AuthResponse { Success = false, Message = "invalid credentials" };

            var roles = await _userManager.GetRolesAsync(user);
            var membership = _membershipRepo.GetByUserId(user.Id);
            var token = GenerateJwtToken(user, membership, roles);  
            return new AuthResponse {
                Success = true,
                Message = "login successful.",
                UserId = user.Id,
                Token = token,
                MembershipId = membership?.MembershipId,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Roles = roles
            };
        }

        private string GenerateJwtToken(ApplicationUser user, Membership? membership, IList<string> roles ){
            var jwtsettings = _configuration.GetSection("Jwt");
            var keyString = jwtsettings["Key"] ?? jwtsettings["key"]!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>{
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, user.FullName ?? string.Empty),
            };

            if (membership != null)
                claims.Add(new Claim("MembershipId", membership.MembershipId.ToString()));

            foreach(var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
            
            var token = new JwtSecurityToken(
                issuer: jwtsettings["Issuer"],
                audience: jwtsettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtsettings["DurationInMinutes"] ?? "60")), 
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
