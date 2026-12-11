// RVN010 - Unsupported method call inside RavenDB query expression
// https://ravendb.net/l/5X6TTO
//
// LINQ query lambdas (Where, OrderBy, Select, ...) are translated to RQL and run on the
// server. Your own methods cannot be translated, so the query throws at runtime.
//
// Fix: inline the logic, compute the value before the query, or materialize first and
// continue on the client.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public static class RVN010_ProductFilters
{
    public static bool IsPremium(decimal price) => price > 50;
}

public static class RVN010_QueryUnsupportedMethodCall
{
    public static List<Product> Bad(IDocumentSession session)
    {
        // RVN010: 'IsPremium' is user-defined and cannot be translated to RQL
        return session.Query<Product>()
            .Where(p => RVN010_ProductFilters.IsPremium(p.PricePerUnit))
            .Take(20)
            .ToList();
    }

    public static async Task<List<Product>> BadAsync(IAsyncDocumentSession session)
    {
        // RVN010: same as above, async flavor
        return await session.Query<Product>()
            .Where(p => RVN010_ProductFilters.IsPremium(p.PricePerUnit))
            .Take(20)
            .ToListAsync();
    }

    public static List<Product> Good(IDocumentSession session)
    {
        // OK: the predicate is written so RavenDB can translate it
        return session.Query<Product>()
            .Where(p => p.PricePerUnit > 50)
            .Take(20)
            .ToList();
    }
}
