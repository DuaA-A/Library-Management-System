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

        modelBuilder.Entity<Book>(entity => {
            entity.HasKey(book => book.BookId);

            entity.Property(book => book.BookId)
                .HasColumnName("BookId");

            entity.HasIndex(book => book.ISBN)
                .IsUnique();

            entity.Property(book => book.ISBN)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(book => book.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(book => book.Author)
                .IsRequired()
                .HasMaxLength(150);

            //entity.Property(book => book.IsAvailable)
            //    .IsRequired();

            entity.Property(book => book.AvailableCopies)
                .IsRequired()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<Member>(entity => {
            entity.HasKey(member => member.MemberId);

            entity.Property(member => member.IsPremiumMember)
                .IsRequired();

            //entity.Property(member => member.Name)
            //    .IsRequired()
            //    .HasMaxLength(100);

            entity.HasOne(member => member.User)
            .WithOne(user => user.MemberProfile)
            .HasForeignKey<Member>(member => member.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        });

        modelBuilder.Entity<Loan>(entity => {
            entity.HasKey(loan => loan.LoanId);

            entity.HasOne(loan => loan.Book)
                .WithMany()
                .HasForeignKey("BookId")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(loan => loan.Member)
                .WithMany()
                .HasForeignKey("MemberId")
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(loan => loan.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(loan => loan.LoanDate)
                .IsRequired();

            entity.Property(loan => loan.DueDate)
                .IsRequired();
        });

        modelBuilder.Entity<RentalRequest>(entity =>
        {
            entity.HasKey(request => request.RentalRequestId);
            
            entity.Property(request => request.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(request => request.RequestDate)
                .IsRequired();
            
            entity.HasOne(request => request.Member)
                    .WithMany(member => member.RentalRequests)
                    .HasForeignKey(request => request.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(request => request.Book)
            .WithMany()
            .HasForeignKey(request => request.BookId)
            .OnDelete(DeleteBehavior.Restrict);
            entity.Property(request => request.ReviewedAt)
               .IsRequired(false);


        });
    }
}
