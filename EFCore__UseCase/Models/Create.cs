using EFCore.Application.Contracts.ProductCategory;
using Microsoft.AspNetCore.Mvc;

namespace EFCore__UseCase.Models
{
    using System.ComponentModel.DataAnnotations;

    namespace EFCore__UseCase.Models
    {
        public class CreateProductCategoryModel
        {
            [Required]
            public string Name { get; set; }
        }
    }

}
