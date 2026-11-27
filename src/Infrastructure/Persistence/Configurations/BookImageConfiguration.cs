using Domain.Books;
using Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Persistence.Configurations;
public sealed class BookImageConfiguration : IEntityTypeConfiguration<BookImage>
{
    public void Configure(EntityTypeBuilder<BookImage> builder)
    {
        builder.HasKey(x => x.Id);
builder.Property(x => x.Id).ValueGeneratedNever();
builder.Property(x => x.OriginalName).IsRequired();
builder.HasOne(x => x.Book).WithMany(x => x.Images).HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Cascade);
    }
}
