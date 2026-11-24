using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(m => m.MembershipId);

            builder.Property(m => m.IsPremiumMember)
                .IsRequired();

            builder.Property(m => m.MaxBorrowedBooks)
                .IsRequired();

            builder.Property(m => m.CreatedAt)
                .IsRequired();

            builder.HasOne(m => m.User)
                .WithOne(u => u.Membership)
                .HasForeignKey<Membership>(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
