using EFCore.Domain.ProductCategoryAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.Domain.productAgg
{
    public class Product
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal UnitPrice { get; set; }
        public bool IsRemoved { get; set; }
        public int CategoryId { get; set; }
        public DateTime CreationDate { get; set; }
        public ProductCategory ProductCategory { get; set; }

        public Product(string name, decimal unitPrice, int categoryId)
        {
            Name = name;
            UnitPrice = unitPrice;
            CategoryId = categoryId;
            CreationDate = DateTime.Now;
        }
        public void Edit(string name, decimal unitPrice, int categoryId)
        {
            Name = name;
            UnitPrice = unitPrice;
            CategoryId = categoryId;
        }
        public void Remove()
        {
            IsRemoved = true;
        }
        public void ReStor()
        {
            IsRemoved = false;
        }
    }
}
