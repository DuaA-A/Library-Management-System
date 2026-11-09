using LibraryManagment.Entitiies;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagment.Data;

public class LibraryDbContext : DbContext{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options): base(options){
    }

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Member> Members => Set<Member>();

    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder){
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

            entity.Property(book => book.IsAvailable)
                .IsRequired();
        });

        modelBuilder.Entity<Member>(entity => {
            entity.HasKey(member => member.MemberId);

            entity.Property(member => member.Name)
                .IsRequired()
                .HasMaxLength(100);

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
    }
}
