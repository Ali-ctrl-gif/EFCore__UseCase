using EFCore.Domain.productAgg;
using EFCore.Domain.ProductCategoryAgg;
using EFCore.Infrastructure.EFCore.Mapping;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Infrastructure.EFCore
{
    public class EfContext : DbContext
    {
        public DbSet<Product>Products { get; set; }
        public DbSet<ProductCategory> productCategories { get; set; }
        
        
        public EfContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new ProductMapping());
            //modelBuilder.ApplyConfiguration(new ProductCategoryMapping());

            var assembly = typeof(ProductMapping).Assembly;
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
