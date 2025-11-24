using EFCore.Application.Contracts.ProductCategory;
using EFCore.Application.Contracts;
using EFCore.Domain.ProductCategoryAgg;
using System.Collections.Generic;

namespace EFCore.Application
{
    public class ProductCategoryApplication : IProductCategoryApplication

    {
        private readonly IProductCategoryRepository productCategoryRepository;

        public ProductCategoryApplication(IProductCategoryRepository productCategoryRepository)
        {
            this.productCategoryRepository = productCategoryRepository;
        }

        public void Create(CreateProductCategory command)
        {
            if (productCategoryRepository.Exists(command.Name))
                return;

            var productCategory = new ProductCategory(command.Name);
            productCategoryRepository.Create(productCategory);
            productCategoryRepository.SaveChanges();
        }

        public void Edit(EditProductCategory command)
        {
            var productCategory = productCategoryRepository.Get(command.id);
            if (productCategory == null)
                return;

            productCategory.Edit(command.Name);
            productCategoryRepository.SaveChanges();
        }

        public List<ProductCategoryViewModel> Search(string name)
        {
            return productCategoryRepository.Search(name);
        }

        public void SaveChanges()
        {
            productCategoryRepository.SaveChanges();
        }

        public EditProductCategory GetDetails(int id)
        {
            return productCategoryRepository.GetDetails(id);   
        }
    }
}
