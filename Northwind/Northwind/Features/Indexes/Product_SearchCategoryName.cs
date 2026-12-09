using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.Indexes
{
    public class Product_SearchCategoryName : AbstractIndexCreationTask<Product, Product_SearchCategoryName.Result>
    {
        public class Result
        {
            public string Name { get; set; }

            public string CategoryName { get; set; }

            public string Supplier { get; set; }

            public decimal PricePerUnit { get; set; }
        }

        public Product_SearchCategoryName()
        {
            Map = products => from product in products
                              let category = LoadDocument<Category>(product.Category)
                              select new Result
                              {
                                  Name = product.Name,
                                  CategoryName = category.Name,
                                  Supplier = product.Supplier,
                                  PricePerUnit = product.PricePerUnit
                              };

            Store(x => x.CategoryName, FieldStorage.Yes);
        }
    }
}
