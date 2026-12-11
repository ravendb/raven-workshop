// RVN007 - Query field not defined in the index
// https://ravendb.net/l/148URW
//
// A query against a static index can only filter, sort or search on fields the index
// Map produces. Anything else compiles, but the server rejects the query at runtime.
//
// Here the index maps {Company, OrderedAt}, but the query filters on Freight and sorts
// on ShippedAt.
//
// Fix: add the field to the index Map, or query something the index has.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public class RVN007_Orders_ByCompany : AbstractIndexCreationTask<Order>
{
    public RVN007_Orders_ByCompany()
    {
        Map = orders => from o in orders
                        select new { o.Company, o.OrderedAt };
    }
}

public static class RVN007_QueryFieldNotIndexed
{
    public static List<Order> Bad(IDocumentSession session)
    {
        // RVN007: 'Freight' is not indexed by 'RVN007_Orders_ByCompany'
        return session.Query<Order, RVN007_Orders_ByCompany>()
            .Where(o => o.Freight > 100)
            .Take(20)
            .ToList();
    }

    public static async Task<List<Order>> BadSortAsync(IAsyncDocumentSession session, string companyId)
    {
        // RVN007: 'ShippedAt' is not indexed by 'RVN007_Orders_ByCompany'
        return await session.Query<Order, RVN007_Orders_ByCompany>()
            .Where(o => o.Company == companyId)
            .OrderBy(o => o.ShippedAt)
            .Take(20)
            .ToListAsync();
    }

    public static List<Order> Good(IDocumentSession session, string companyId)
    {
        // OK: both fields come from the index Map
        return session.Query<Order, RVN007_Orders_ByCompany>()
            .Where(o => o.Company == companyId && o.OrderedAt >= new DateTime(1998, 1, 1))
            .OrderByDescending(o => o.OrderedAt)
            .Take(20)
            .ToList();
    }
}
