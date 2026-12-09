using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.Indexes
{
    public class Product_Search : AbstractIndexCreationTask<Product, Product_Search.Result>
    {
        public class Result
        {
            public string Name { get; set; }

            public string Category { get; set; }

            public string Supplier { get; set; }

            public decimal PricePerUnit { get; set; }
        }

        public Product_Search()
        {
            Map = products => from product in products
                              select new Result
                              {
                                  Name = product.Name,
                                  Category = product.Category,
                                  Supplier = product.Supplier,
                                  PricePerUnit = product.PricePerUnit
                              };
        }
    }
}
