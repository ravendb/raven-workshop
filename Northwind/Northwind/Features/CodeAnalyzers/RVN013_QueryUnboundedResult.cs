// RVN013 - Query result is not bounded by Take()
// https://ravendb.net/l/CCHF6Z
//
// Without .Take(n) the query returns every matching document: the server applies no
// default limit and the client only sends one when you set it. The result size is
// whatever the database happens to hold today.
//
// Fix: add .Take(n) before ToList/ToArray/etc. For "really all of them", use streaming
// (see Features/Streaming).
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public static class RVN013_QueryUnboundedResult
{
    public static List<Order> Bad(IDocumentSession session, string companyId)
    {
        // RVN013: 'ToList' returns an unbounded result set
        return session.Query<Order>()
            .Where(o => o.Company == companyId)
            .ToList();
    }

    public static async Task<List<Order>> BadAsync(IAsyncDocumentSession session, string companyId)
    {
        // RVN013: 'ToListAsync' returns an unbounded result set
        return await session.Query<Order>()
            .Where(o => o.Company == companyId)
            .ToListAsync();
    }

    public static List<Order> Good(IDocumentSession session, string companyId)
    {
        // OK: the limit is explicit and visible at the call site
        return session.Query<Order>()
            .Where(o => o.Company == companyId)
            .OrderByDescending(o => o.OrderedAt)
            .Take(50)
            .ToList();
    }
}
