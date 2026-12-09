using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.Indexes
{
    public class Orders_ProductCont : AbstractIndexCreationTask<Order, Orders_ProductCont.Result>
    {
        public class Result
        {
            public string Id { get; set; }

            public string Company { get; set; }

            public string Employee { get; set; }

            public bool AnyProductDiscontinued { get; set; }
        }

        public Orders_ProductCont()
        {
            Map = orders => from order in orders
                select new Result
                {
                    Company = order.Company,
                    Employee = order.Employee,
                    AnyProductDiscontinued = order.Lines
                        .Any(x => LoadDocument<Product>(x.Product).Discontinued)
                };

            Store(nameof(Result.AnyProductDiscontinued), FieldStorage.Yes);
        }
    }
}