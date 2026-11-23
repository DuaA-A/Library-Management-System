using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace DataAccessLayer.Data.Configurations;
public class MemberConfigration : IEntityTypeConfiguration<Member>{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
            builder.HasKey(member => member.MemberId);

            builder.Property(member => member.IsPremiumMember)
                .IsRequired();

            //entity.Property(member => member.Name)
            //    .IsRequired()
            //    .HasMaxLength(100);

            builder.HasOne(member => member.User)
            .WithOne(user => user.MemberProfile)
            .HasForeignKey<Member>(member => member.UserId)
            .OnDelete(DeleteBehavior.Cascade);

    }


}