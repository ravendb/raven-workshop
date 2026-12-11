// RVN003 - ProjectInto called more than once in a query chain
// https://ravendb.net/l/5EDKFL
//
// A query can only have one projection. Calling .ProjectInto a second time compiles
// fine but throws InvalidOperationException at runtime, because the projection is
// already registered.
//
// Fix: project once, into the shape you actually need.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public static class RVN003_DoubleProjectInto
{
    public class OrderSummary
    {
        public string Company { get; set; }
        public decimal Freight { get; set; }
    }

    public class OrderCompany
    {
        public string Company { get; set; }
    }

    public static List<OrderCompany> Bad(IDocumentSession session)
    {
        // RVN003: ProjectInto is called more than once on the same query chain
        return session.Query<Order>()
            .Take(20)
            .ProjectInto<OrderSummary>()
            .ProjectInto<OrderCompany>()
            .ToList();
    }

    public static async Task<List<OrderCompany>> BadAsync(IAsyncDocumentSession session)
    {
        // RVN003: ProjectInto is called more than once on the same query chain
        return await session.Query<Order>()
            .Take(20)
            .ProjectInto<OrderSummary>()
            .ProjectInto<OrderCompany>()
            .ToListAsync();
    }

    public static List<OrderCompany> Good(IDocumentSession session)
    {
        // OK: a single projection
        return session.Query<Order>()
            .Take(20)
            .ProjectInto<OrderCompany>()
            .ToList();
    }
}
