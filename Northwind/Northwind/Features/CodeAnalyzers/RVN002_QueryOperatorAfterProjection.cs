// RVN002 - RavenDB query operator after projection
// https://ravendb.net/l/HXYWDE
//
// A projection (.ProjectInto or .Select) changes the element type of the query.
// Filtering or ordering placed after it works on the projected shape, not on the
// indexed document, so it is easy to end up with a query that does not mean what it says.
//
// Fix: filter and order first, project last.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public static class RVN002_QueryOperatorAfterProjection
{
    public class ProductSummary
    {
        public string Name { get; set; }
        public decimal PricePerUnit { get; set; }
    }

    public static List<ProductSummary> Bad(IDocumentSession session)
    {
        // RVN002: 'Where' is called after a projection
        return session.Query<Product>()
            .ProjectInto<ProductSummary>()
            .Where(x => x.PricePerUnit > 50)
            .Take(20)
            .ToList();
    }

    public static async Task<List<ProductSummary>> BadAsync(IAsyncDocumentSession session)
    {
        // RVN002: 'Where' is called after a projection
        return await session.Query<Product>()
            .ProjectInto<ProductSummary>()
            .Where(x => x.PricePerUnit > 50)
            .Take(20)
            .ToListAsync();
    }

    public static List<ProductSummary> Good(IDocumentSession session)
    {
        // OK: filter and page first, project last
        return session.Query<Product>()
            .Where(x => x.PricePerUnit > 50)
            .Take(20)
            .ProjectInto<ProductSummary>()
            .ToList();
    }
}
