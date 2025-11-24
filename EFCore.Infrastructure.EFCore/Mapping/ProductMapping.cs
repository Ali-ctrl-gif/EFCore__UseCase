using EFCore.Domain.productAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore.Infrastructure.EFCore.Mapping
{
    public class ProductMapping : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.Id);


            builder.Property(n => n.Name)
                .IsRequired()
                .HasMaxLength(255);


            builder.HasOne(c => c.ProductCategory)
                .WithMany(p => p.Products)
                .HasForeignKey(c => c.CategoryId);
        }
    }
}
