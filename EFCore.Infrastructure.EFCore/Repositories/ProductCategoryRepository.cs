using EFCore.Application.Contracts.ProductCategory;
using EFCore.Domain.ProductCategoryAgg;

namespace EFCore.Infrastructure.EFCore.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly EfContext efContext;
        public ProductCategoryRepository(EfContext efContext)
        {
            this.efContext = efContext;
        }

        public void Create(ProductCategory ProductCategory)
        {
            efContext.productCategories.Add(ProductCategory);
            SaveChanges();
        }

        public bool Exists(string name)
        {
            return efContext.productCategories.Any(d => d.name == name);
        }

        public ProductCategory Get(int id)
        {
            return efContext.productCategories.FirstOrDefault(i => i.id == id);
        }

        public EditProductCategory GetDetails(int id)
        {
            return efContext.productCategories.Select(x => new EditProductCategory
            {
                id = x.id,
                Name = x.name
            }).FirstOrDefault(x => x.id ==  id);
        }

        public void SaveChanges()
        {
            efContext.SaveChanges();
        }
        public List<ProductCategoryViewModel> Search(string name)
        {
            var query = efContext.productCategories.Select(x => new ProductCategoryViewModel
            {
                id = x.id,
                name = x.name,
                CreationDate = x.CreationDate
            });

            if(!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(x => x.name == name);
            }
            return query.OrderBy(x => x.id).ToList();
        }
    }
}
