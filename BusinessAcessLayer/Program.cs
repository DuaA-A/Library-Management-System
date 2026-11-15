using System;
using System.Security.Claims;
using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    "Host=localhost;Port=5432;Database=LibraryManagementDb;Username=postgres;Password=1234";

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseNpgsql(connectionString));

// ASP.NET Core Identity configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<LibraryDbContext>()
.AddDefaultTokenProviders();

// Authentication with Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "LibraryAuthCookie";
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(IdentityService.AdminRole));
    options.AddPolicy("UserOnly", policy => policy.RequireRole(IdentityService.UserRole));
});

// Register Repositories
builder.Services.AddScoped<BookRepository>();
builder.Services.AddScoped<MemberRepository>();
builder.Services.AddScoped<LoanRepository>();
builder.Services.AddScoped<RentalRequestRepository>();

// Register Services
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<LoanService>();
builder.Services.AddScoped<RentalRequestService>();
builder.Services.AddScoped<IdentityService>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Middleware to support optional X-User-Email / X-User-Id header for lightweight API clients/testing
app.Use(async (context, next) =>
{
    if (!context.User.Identity?.IsAuthenticated ?? true)
    {
        var emailHeader = context.Request.Headers["X-User-Email"].FirstOrDefault();
        if (!string.IsNullOrEmpty(emailHeader))
        {
            using var scope = app.Services.CreateScope();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userMgr.FindByEmailAsync(emailHeader);
            if (user != null)
            {
                var roles = await userMgr.GetRolesAsync(user);
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.FullName ?? user.UserName ?? string.Empty),
                    new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
                };
                foreach (var r in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, r));
                }
                var identity = new ClaimsIdentity(claims, "HeaderAuth");
                context.User = new ClaimsPrincipal(identity);
            }
        }
    }
    await next();
});

// US-0: Seed 1 admin user and roles on startup
using (var scope = app.Services.CreateScope())
{
    try
    {
        var idService = scope.ServiceProvider.GetRequiredService<IdentityService>();
        var adminEmail = builder.Configuration["AdminSeed:Email"] ?? "admin@library.com";
        var adminPassword = builder.Configuration["AdminSeed:Password"] ?? "AdminPassword123!";
        var adminName = builder.Configuration["AdminSeed:FullName"] ?? "System Super Admin";
        await idService.SeedAdminAndRolesAsync(adminEmail, adminPassword, adminName);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Admin seeding skipped or database not reachable.");
    }
}

// Root test route
app.MapGet("/", () => Results.Ok(new
{
    Application = "Book Rental System API",
    Version = "1.0",
    Status = "Healthy"
}));

// ==========================================
// PUBLIC & BROWSE ROUTES
// ==========================================
var publicGroup = app.MapGroup("/api");

// US-2: User sees a list of books with title, author, and availability
publicGroup.MapGet("/books", (BookService bookService) =>
{
    var books = bookService.GetAllBooks()
        .Select(b => new BookDto
        {
            BookId = b.BookId,
            ISBN = b.ISBN,
            Title = b.Title,
            Author = b.Author,
            AvailableCopies = b.AvailableCopies
        });
    return Results.Ok(books);
});

// Search books
publicGroup.MapGet("/books/search", (string? query, BookService bookService) =>
{
    var results = bookService.SearchBooks(query ?? string.Empty)
        .Select(b => new BookDto
        {
            BookId = b.BookId,
            ISBN = b.ISBN,
            Title = b.Title,
            Author = b.Author,
            AvailableCopies = b.AvailableCopies
        });
    return Results.Ok(results);
});

// ==========================================
// US-0: IDENTITY ROUTES
// ==========================================
var authGroup = app.MapGroup("/api/auth");

// US-0: User Can Register
authGroup.MapPost("/register", async (RegisterMemberDto dto, IdentityService identityService) =>
{
    var result = await identityService.RegisterUserAsync(dto);
    if (!result.Success)
        return Results.BadRequest(result);

    return Results.Ok(result);
});

// US-0: User Can Login
authGroup.MapPost("/login", async (LoginDto dto, IdentityService identityService, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, HttpContext httpContext) =>
{
    var result = await identityService.LoginAsync(dto);
    if (!result.Success)
        return Results.BadRequest(result);

    var user = await userManager.FindByEmailAsync(dto.Email);
    if (user != null)
    {
        await signInManager.SignInAsync(user, isPersistent: true);
    }

    return Results.Ok(result);
});

// Logout
authGroup.MapPost("/logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Ok(new { Message = "Logged out successfully." });
});

// ==========================================
// ADMIN ROUTES (HINT: use app.Map() to differentiate)
// ==========================================
var adminGroup = app.MapGroup("/api/admin");

// Helper to check admin role
static bool IsAdmin(ClaimsPrincipal user) =>
    user.IsInRole(IdentityService.AdminRole);

// US-0: Admin Users cannot register, only super admin / admin can add new admin
adminGroup.MapPost("/create-admin", async (CreateAdminDto dto, IdentityService identityService, HttpContext context) =>
{
    if (!IsAdmin(context.User))
        return Results.Json(new { Error = "Forbidden: Only an admin can add new admins." }, statusCode: StatusCodes.Status403Forbidden);

    var result = await identityService.CreateAdminAsync(dto);
    if (!result.Success)
        return Results.BadRequest(result);

    return Results.Ok(result);
});

// US-1: Admin adds books
adminGroup.MapPost("/books", (CreateBookDto dto, BookService bookService, HttpContext context) =>
{
    if (!IsAdmin(context.User))
        return Results.Json(new { Error = "Forbidden: Only admins can add books." }, statusCode: StatusCodes.Status403Forbidden);

    var result = bookService.CreateBook(dto.ISBN, dto.Title, dto.Author, dto.AvailableCopies);
    if (!result.Success)
        return Results.BadRequest(new { Error = result.Message });

    var bookDto = new BookDto
    {
        BookId = result.Book!.BookId,
        ISBN = result.Book.ISBN,
        Title = result.Book.Title,
        Author = result.Book.Author,
        AvailableCopies = result.Book.AvailableCopies
    };

    return Results.Created($"/api/books/{bookDto.BookId}", bookDto);
});

// US-3: Admin sees a list of pending requests with user name, book, and request date
adminGroup.MapGet("/rental-requests/pending", (RentalRequestService rentalService, HttpContext context) =>
{
    if (!IsAdmin(context.User))
        return Results.Json(new { Error = "Forbidden: Only admins can view pending requests." }, statusCode: StatusCodes.Status403Forbidden);

    var pending = rentalService.GetPendingRequests();
    return Results.Ok(pending);
});

// US-3: Admin approves rental request
adminGroup.MapPost("/rental-requests/{id:guid}/approve", (Guid id, RentalRequestService rentalService, HttpContext context) =>
{
    if (!IsAdmin(context.User))
        return Results.Json(new { Error = "Forbidden: Only admins can approve requests." }, statusCode: StatusCodes.Status403Forbidden);

    var result = rentalService.ApproveRentalRequest(id);
    if (!result.Success)
        return Results.BadRequest(new { Error = result.Message });

    return Results.Ok(new { Message = result.Message });
});

// US-3: Admin rejects rental request
adminGroup.MapPost("/rental-requests/{id:guid}/reject", (Guid id, RentalRequestService rentalService, HttpContext context) =>
{
    if (!IsAdmin(context.User))
        return Results.Json(new { Error = "Forbidden: Only admins can reject requests." }, statusCode: StatusCodes.Status403Forbidden);

    var result = rentalService.RejectRentalRequest(id);
    if (!result.Success)
        return Results.BadRequest(new { Error = result.Message });

    return Results.Ok(new { Message = result.Message });
});

// Admin views all loans
adminGroup.MapGet("/loans", (LoanRepository loanRepo, HttpContext context) =>
{
    if (!IsAdmin(context.User))
        return Results.Json(new { Error = "Forbidden." }, statusCode: StatusCodes.Status403Forbidden);

    var loans = loanRepo.GetAllLoans()
        .Select(l => new LoanDto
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
    return Results.Ok(loans);
});

// ==========================================
// USER ROUTES (HINT: use app.Map() to differentiate)
// ==========================================
var userGroup = app.MapGroup("/api/user");

// Helper to get authenticated user's Member profile
static Member? GetMember(ClaimsPrincipal principal, MemberService memberService)
{
    var userIdStr = principal.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
        return null;

    return memberService.GetMemberByUserId(userId);
}

// US-2: User browses books with availability
userGroup.MapGet("/books", (BookService bookService) =>
{
    var books = bookService.GetAllBooks()
        .Select(b => new BookDto
        {
            BookId = b.BookId,
            ISBN = b.ISBN,
            Title = b.Title,
            Author = b.Author,
            AvailableCopies = b.AvailableCopies
        });
    return Results.Ok(books);
});

// US-2: User requests a rental
userGroup.MapPost("/rental-requests", (CreateRentalRequestDto dto, RentalRequestService rentalService, MemberService memberService, HttpContext context) =>
{
    var member = GetMember(context.User, memberService);
    if (member == null)
        return Results.BadRequest(new { Error = "Authenticated member profile not found. Please log in as a registered user." });

    var result = rentalService.RequestRental(member.MemberId, dto.BookId);
    if (!result.Success)
        return Results.BadRequest(new { Error = result.Message });

    return Results.Ok(result.Request);
});

// US-4: User views rental request status
userGroup.MapGet("/rental-requests", (RentalRequestService rentalService, MemberService memberService, HttpContext context) =>
{
    var member = GetMember(context.User, memberService);
    if (member == null)
        return Results.BadRequest(new { Error = "Authenticated member profile not found. Please log in as a registered user." });

    var requests = rentalService.GetUserRentalRequests(member.MemberId);
    return Results.Ok(requests);
});

// User views their active loans
userGroup.MapGet("/loans", (LoanService loanService, MemberService memberService, HttpContext context) =>
{
    var member = GetMember(context.User, memberService);
    if (member == null)
        return Results.BadRequest(new { Error = "Authenticated member profile not found." });

    var activeLoans = loanService.GetActiveLoans(member.MemberId)
        .Select(l => new LoanDto
        {
            LoanId = l.LoanId,
            BookId = l.BookId,
            BookTitle = l.Book?.Title ?? "Unknown",
            BookIsbn = l.Book?.ISBN ?? string.Empty,
            MemberId = l.MemberId,
            MemberName = member.User?.FullName ?? "Member",
            LoanDate = l.LoanDate,
            DueDate = l.DueDate,
            ActualReturnDate = l.ActualReturnDate,
            Status = l.Status
        });
    return Results.Ok(activeLoans);
});

app.Run();
