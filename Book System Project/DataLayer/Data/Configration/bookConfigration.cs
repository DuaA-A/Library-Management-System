using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace DataAccessLayer.Data.Configurations;
public class bookConfigration : IEntityTypeConfiguration<Book>{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
            builder.HasKey(book => book.BookId);

            builder.Property(book => book.BookId)
                .HasColumnName("BookId");

            builder.HasIndex(book => book.ISBN)
                .IsUnique();

            builder.Property(book => book.ISBN)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(book => book.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(book => book.Author)
                .IsRequired()
                .HasMaxLength(150);

            //entity.Property(book => book.IsAvailable)
            //    .IsRequired();

            builder.Property(book => book.AvailableCopies)
                .IsRequired()
                .IsConcurrencyToken();

    }


}