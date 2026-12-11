// RVN014 - Index Map fans out over a collection
// https://ravendb.net/l/9S4SVZ
//
// A fan-out index produces one index entry per element of a nested collection
// (SelectMany, or a second "from" in query syntax), so one document turns into many
// index entries. The server warns about the same thing at runtime
// (WarnIndexOutputsPerDocument).
//
// This is NOT always wrong: indexing order lines is a classic, intentional fan-out.
// The rule asks you to check that the fan-out is on purpose and that the collection
// stays small. When it is on purpose, say so with #pragma warning disable RVN014,
// as in RVN014_Intentional_Orders_ByProduct below.
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.CodeAnalyzers;

public class RVN014_Bad_OrderLines_MethodSyntax : AbstractIndexCreationTask<Order>
{
    public RVN014_Bad_OrderLines_MethodSyntax()
    {
        // RVN014: Map fans out via 'SelectMany'
        Map = orders => orders
            .SelectMany(o => o.Lines)
            .Select(l => new { l.Product, l.Quantity });
    }
}

public class RVN014_Bad_OrderLines_QuerySyntax : AbstractIndexCreationTask<Order>
{
    public RVN014_Bad_OrderLines_QuerySyntax()
    {
        // RVN014 (on the inner 'from'): same fan-out, query syntax
        Map = orders => from o in orders
                        from l in o.Lines
                        select new { l.Product, l.Quantity };
    }
}

public class RVN014_Good_Orders_Summary : AbstractIndexCreationTask<Order>
{
    public RVN014_Good_Orders_Summary()
    {
        // OK: one index entry per order
        Map = orders => from o in orders
                        select new
                        {
                            o.Company,
                            Products = o.Lines.Select(l => l.Product),
                            LineCount = o.Lines.Count
                        };
    }
}

public class RVN014_Intentional_Orders_ByProduct : AbstractIndexCreationTask<Order>
{
    public RVN014_Intentional_Orders_ByProduct()
    {
        // OK: the fan-out is the point of this index, and an order has a handful of lines.
#pragma warning disable RVN014 // intentional fan-out: one entry per order line
        Map = orders => from o in orders
                        from l in o.Lines
                        select new { l.Product, l.Quantity, o.OrderedAt };
#pragma warning restore RVN014
    }
}
