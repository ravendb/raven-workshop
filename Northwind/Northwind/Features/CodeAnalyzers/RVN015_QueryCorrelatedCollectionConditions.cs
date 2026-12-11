// RVN015 - Correlated conditions over a nested collection in a dynamic query
// https://ravendb.net/l/K81PWT
//
// The auto index behind a dynamic query flattens Lines into Lines[].Product and
// Lines[].Discount, so it cannot tell which line matched which condition: "product X
// with a discount" would become "product X on some line, a discount on some line".
// Conditions on the same field silently match across different lines; conditions on
// different fields, like these, are rejected by the client with
// InvalidOperationException before the query even runs.
//
// Fix: query a static index whose Map fans out one entry per line, so both conditions
// hit the same entry.
using System.Collections.Generic;
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public static class RVN015_QueryCorrelatedCollectionConditions
{
    public static List<Order> Bad(IDocumentSession session, string productId)
    {
        // RVN015: 'Any' over 'o.Lines' combines conditions that the auto index
        //         matches against different lines
        return session.Query<Order>()
            .Where(o => o.Lines.Any(l => l.Product == productId && l.Discount > 0))
            .Take(50)
            .ToList();
    }

    public static List<Order> Good(IDocumentSession session, string productId)
    {
        // OK: the fan-out index has one entry per line, so both conditions hit the same line
        return session.Query<RVN015_Orders_ByLine.Entry, RVN015_Orders_ByLine>()
            .Where(x => x.Product == productId && x.Discount > 0)
            .OfType<Order>()
            .Take(50)
            .ToList();
    }

    public static List<Order> Uncorrelated(IDocumentSession session, string productId)
    {
        // Not reported: two separate Any() calls say "some line is product X and some
        // (maybe other) line is discounted" - which is exactly what the auto index does.
        return session.Query<Order>()
            .Where(o => o.Lines.Any(l => l.Product == productId) && o.Lines.Any(l => l.Discount > 0))
            .Take(50)
            .ToList();
    }
}

public class RVN015_Orders_ByLine : AbstractIndexCreationTask<Order, RVN015_Orders_ByLine.Entry>
{
    public class Entry
    {
        public string Product { get; set; }
        public decimal Discount { get; set; }
    }

    public RVN015_Orders_ByLine()
    {
        // The fan-out is the fix here, so RVN014 is suppressed on purpose.
#pragma warning disable RVN014 // intentional fan-out: one entry per order line
        Map = orders => from o in orders
                        from l in o.Lines
                        select new Entry { Product = l.Product, Discount = l.Discount };
#pragma warning restore RVN014
    }
}
