using EFCore.Application.Contracts.Product;
using EFCore.Application.Contracts.ProductCategory;

namespace EFCore__UseCase.Models
{
    public class ProductModel
    {
        public List<ProductViewModel> Product { get; set; }
    }
}
