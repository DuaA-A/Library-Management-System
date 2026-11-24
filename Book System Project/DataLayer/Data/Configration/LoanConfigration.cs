using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Configurations
{
    public class LoanConfigration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> entity)
        {
            entity.HasKey(loan => loan.LoanId);

            entity.HasOne(loan => loan.Book)
                .WithMany()
                .HasForeignKey(loan => loan.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(loan => loan.User)
                .WithMany(user => user.Loans)
                .HasForeignKey(loan => loan.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(loan => loan.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(loan => loan.LoanDate)
                .IsRequired();

            entity.Property(loan => loan.DueDate)
                .IsRequired();
        }
    }
}
