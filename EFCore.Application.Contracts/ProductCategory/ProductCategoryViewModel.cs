using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Application.Contracts.ProductCategory
{
    public class ProductCategoryViewModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
