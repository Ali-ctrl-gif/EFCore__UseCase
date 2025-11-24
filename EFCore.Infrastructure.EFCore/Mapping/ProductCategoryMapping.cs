using EFCore.Domain.ProductCategoryAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Infrastructure.EFCore.Mapping
{
    internal class ProductCategoryMapping : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.ToTable("ProductCategories");
            builder.HasKey(b => b.id);
            builder.Property(n => n.name)
                .IsRequired()
                .HasMaxLength(255);

            builder.HasMany(p => p.Products)
                .WithOne(c => c.ProductCategory)
                .HasForeignKey(c => c.CategoryId);
        }
    }
}
