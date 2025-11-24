using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Application.Contracts.ProductCategory
{
    public class EditProductCategory : CreateProductCategory
    {
        public int id { get; set; }
    }
}
