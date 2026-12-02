using CleanArchitecture.Domain.BookAggregate;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.Persistence.Configurations;

public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Book");

        builder.HasKey(book => book.Id);
        builder.Property(book => book.Id)
            .ValueGeneratedNever();

        builder.Property(book => book.Name)
            .IsRequired();

        builder.Property(book => book.Description)
            .IsRequired();
    }
}
