using EFCore.Domain.productAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Domain.ProductCategoryAgg
{
    public class ProductCategory
    {

        public int id { get; set; }
        public string name { get; set; }
        public DateTime CreationDate { get; set; }
        public List<Product> Products { get; set; }

        public ProductCategory(string name)
        {
            this.name = name;
            Products = new List<Product>();
            CreationDate = DateTime.Now;
        }
        public void Edit(string name)
        {
            this.name = name;
        }
    }
}
