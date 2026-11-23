using DataAccessLayer.Entitiies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data;

public class LibraryDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid> {
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options): base(options){
    }

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Member> Members => Set<Member>();

    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<RentalRequest> RentalRequests => Set<RentalRequest>();


    protected override void OnModelCreating(ModelBuilder modelBuilder){
        
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryDbContext).Assembly);

    }
}
