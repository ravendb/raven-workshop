// RVN012 - Batch independent session operations using the lazy API
// https://ravendb.net/l/N74R8M
//
// Every eager Load or materialized query (ToList, First, ...) is its own HTTP request.
// When a method makes two or more operations that do not depend on each other, register
// them lazily instead: reading the first .Value (or awaiting it) sends all pending lazy
// operations to the server in a single multi-get request.
//
// Fix: session.Advanced.Lazily.Load<T>() and query.Lazily().
// Code fix available: Alt+Enter (Rider) / Ctrl+. (Visual Studio) on the squiggle.
//
// Compare with Features/Lazy, which shows the same optimization at runtime.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public static class RVN012_SessionLazyBatching
{
    public static void Bad(IDocumentSession session, string employeeId, string companyId)
    {
        // RVN012: three independent eager operations = three round-trips
        var employee = session.Load<Employee>(employeeId);
        var company = session.Load<Company>(companyId);
        var orders = session.Query<Order>()
            .Where(o => o.Company == companyId && o.Employee == employeeId)
            .Take(10)
            .ToList();
    }

    public static async Task BadAsync(IAsyncDocumentSession session, string employeeId, string companyId)
    {
        // RVN012: same as above, async flavor
        var employee = await session.LoadAsync<Employee>(employeeId);
        var company = await session.LoadAsync<Company>(companyId);
        var orders = await session.Query<Order>()
            .Where(o => o.Company == companyId && o.Employee == employeeId)
            .Take(10)
            .ToListAsync();
    }

    public static void Good(IDocumentSession session, string employeeId, string companyId)
    {
        // OK: register everything lazily...
        var lazyEmployee = session.Advanced.Lazily.Load<Employee>(employeeId);
        var lazyCompany = session.Advanced.Lazily.Load<Company>(companyId);
        var lazyOrders = session.Query<Order>()
            .Where(o => o.Company == companyId && o.Employee == employeeId)
            .Take(10)
            .Lazily();

        // ...and the first .Value sends all three in one round-trip
        Employee employee = lazyEmployee.Value;
        Company company = lazyCompany.Value;
        IEnumerable<Order> orders = lazyOrders.Value;
    }

    public static void Dependent(IDocumentSession session, string orderId)
    {
        // Not reported: the second Load needs the result of the first one, so these two
        // cannot be batched lazily. Use Include to get both in one round-trip instead
        // (see Features/Includes).
        var order = session.Load<Order>(orderId);
        var company = session.Load<Company>(order.Company);
    }
}
