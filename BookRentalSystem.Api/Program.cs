using BusinessLayer.Services;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=LibraryManagementDb;Username=postgres;Password=1234";

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseNpgsql(connectionString));

var jwtSection = builder.Configuration.GetSection("Jwt");
var keyBytes = Encoding.UTF8.GetBytes(jwtSection["Key"]!);

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<LibraryDbContext>()
.AddDefaultTokenProviders();


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SuperAdminOnly", policy => policy.RequireRole(IdentityService.SuperAdminRole));
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(IdentityService.AdminRole));
    options.AddPolicy("UserOnly", policy => policy.RequireRole(IdentityService.UserRole));
});

builder.Services.AddScoped<BookRepository>();
builder.Services.AddScoped<MemberRepository>();
builder.Services.AddScoped<LoanRepository>();
builder.Services.AddScoped<RentalRequestRepository>();

builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<LoanService>();
builder.Services.AddScoped<RentalRequestService>();
builder.Services.AddScoped<IdentityService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Book Rental System API v1");
    c.RoutePrefix = string.Empty; // Serves Swagger UI at the root: http://localhost:5029/
});

// app.UseHttpsRedirection(); // Commented out for smooth local HTTP development
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using(var scope = app.Services.CreateScope()){
    try{
        var identityService = scope.ServiceProvider.GetRequiredService<IdentityService>();
        var adminEmail = builder.Configuration["AdminSeed:Email"] ?? "admin@library.com";
        var adminPassword = builder.Configuration["AdminSeed:Password"] ?? "AdminPassword123!";
        var adminName = builder.Configuration["AdminSeed:FullName"] ?? "System Super Admin";
        await identityService.SeedAdminAndRolesAsync(adminEmail, adminPassword, adminName);
    }
    catch (Exception ex){
        app.Logger.LogWarning(ex, "admin seeding skipped");
    }
}

await app.RunAsync();

