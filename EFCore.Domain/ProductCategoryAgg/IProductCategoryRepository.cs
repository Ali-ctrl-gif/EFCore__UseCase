using EFCore.Application.Contracts.ProductCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Domain.ProductCategoryAgg
{
    public interface IProductCategoryRepository
    {
        ProductCategory Get(int id);
        void Create(ProductCategory category);
        bool Exists(string name);
        EditProductCategory GetDetails(int id);
        void SaveChanges();
        List<ProductCategoryViewModel>Search(string name);
    }
}
