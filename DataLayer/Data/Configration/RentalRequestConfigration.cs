using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Configurations
{
    public class RentalRequestConfigration : IEntityTypeConfiguration<RentalRequest>
    {
        public void Configure(EntityTypeBuilder<RentalRequest> entity)
        { 
            entity.HasKey(request => request.RentalRequestId);

            entity.Property(request => request.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(request => request.RequestDate)
                .IsRequired();

            entity.HasOne(request => request.User)
                .WithMany(user => user.RentalRequests)
                .HasForeignKey(request => request.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(request => request.Book)
                .WithMany()
                .HasForeignKey(request => request.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(request => request.ReviewedAt)
                .IsRequired(false);
        }
    }
}
