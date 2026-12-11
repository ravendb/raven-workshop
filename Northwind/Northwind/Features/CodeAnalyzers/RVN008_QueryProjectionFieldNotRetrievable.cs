// RVN008 - Projected field not retrievable under the applied ProjectionBehavior
// https://ravendb.net/l/LPJ9EL
//
// A projection reads each field from the stored index entry, or falls back to the source
// document. A field that is in neither place comes back empty at runtime. Under
// ProjectionBehavior.FromIndex the document fallback is off, so only stored index fields
// are available (FromIndexOrThrow turns the silent empty value into an exception).
//
// Here the index stores nothing and the query uses FromIndex, so both projected fields
// come back empty: StockValue (computed by the index, not on Product) and even Name
// (it is on Product, but FromIndex turns the document fallback off).
//
// Fix: store the field in the index, drop it from the projection, or allow the
// document fallback with ProjectionBehavior.Default (when the document has the field).
//
// Tip: Features/AdditionalSources/PhoneticSearch/Demo.cs in this workshop trips this rule too.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Queries;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public class RVN008_Products_ByStockValue_NotStored : AbstractIndexCreationTask<Product>
{
    public RVN008_Products_ByStockValue_NotStored()
    {
        Map = products => from p in products
                          select new { p.Name, StockValue = p.PricePerUnit * p.UnitsInStock };
    }
}

public class RVN008_Products_ByStockValue_Stored : AbstractIndexCreationTask<Product, RVN008_Products_ByStockValue_Stored.Entry>
{
    public class Entry
    {
        public string Name { get; set; }
        public decimal StockValue { get; set; }
    }

    public RVN008_Products_ByStockValue_Stored()
    {
        Map = products => from p in products
                          select new Entry { Name = p.Name, StockValue = p.PricePerUnit * p.UnitsInStock };

        Store(x => x.StockValue, FieldStorage.Yes);
    }
}

public static class RVN008_QueryProjectionFieldNotRetrievable
{
    public class ProductStock
    {
        public string Name { get; set; }
        public decimal StockValue { get; set; }
    }

    public static List<ProductStock> Bad(IDocumentSession session)
    {
        // RVN008 (x2): 'Name' and 'StockValue' are not stored in
        //              'RVN008_Products_ByStockValue_NotStored'
        return session.Query<Product, RVN008_Products_ByStockValue_NotStored>()
            .Customize(x => x.Projection(ProjectionBehavior.FromIndex))
            .Take(20)
            .ProjectInto<ProductStock>()
            .ToList();
    }

    public static async Task<List<ProductStock>> BadAsync(IAsyncDocumentSession session)
    {
        // RVN008: same as above, async flavor
        return await session.Query<Product, RVN008_Products_ByStockValue_NotStored>()
            .Customize(x => x.Projection(ProjectionBehavior.FromIndex))
            .Take(20)
            .ProjectInto<ProductStock>()
            .ToListAsync();
    }

    public static List<ProductStock> Good(IDocumentSession session)
    {
        // OK: StockValue is stored in the index, Name falls back to the Product document
        return session.Query<Product, RVN008_Products_ByStockValue_Stored>()
            .Take(20)
            .ProjectInto<ProductStock>()
            .ToList();
    }
}
