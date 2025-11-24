using EFCore.Application.Contracts.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Domain.productAgg
{
    public interface IProductRepository
    {
        Product Get(int id);
        EditProduct GetDetails(int id);
        void Create(Product product);
        bool Exists(string name, int categoryId);
        void Savechanges();
        List<ProductViewModel> Search(ProductSearchModel searchModel);
    }
}
