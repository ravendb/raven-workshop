// RVN009 - Unsupported method call inside index Map/Reduce expression
// https://ravendb.net/l/PGOSBH
//
// Index Map and Reduce expressions are sent to the server as source code and compiled
// there. Your own helper methods do not exist on the server, so the index fails when
// it is deployed.
//
// Fix: inline the logic in the lambda, or ship the helper to the server with
// AdditionalSources (the analyzer understands that - see Features/AdditionalSources).
using System.Collections.Generic;
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.CodeAnalyzers;

public static class RVN009_ProductRules
{
    public static string Normalize(string name) => name.ToLower().Trim();

    public static bool NeedsReorder(int unitsInStock, int reorderLevel) => unitsInStock <= reorderLevel;
}

public class RVN009_Bad_Products_ByName : AbstractIndexCreationTask<Product>
{
    public RVN009_Bad_Products_ByName()
    {
        // RVN009: 'Normalize' and 'NeedsReorder' are user-defined and do not exist on the server
        Map = products => from p in products
                          select new
                          {
                              Name = RVN009_ProductRules.Normalize(p.Name),
                              NeedsReorder = RVN009_ProductRules.NeedsReorder(p.UnitsInStock, p.ReorderLevel)
                          };
    }
}

public class RVN009_Good_Products_ByName_Inlined : AbstractIndexCreationTask<Product>
{
    public RVN009_Good_Products_ByName_Inlined()
    {
        // OK: plain BCL calls and operators translate fine
        Map = products => from p in products
                          select new
                          {
                              Name = p.Name.ToLower().Trim(),
                              NeedsReorder = p.UnitsInStock <= p.ReorderLevel
                          };
    }
}

public class RVN009_Good_Products_ByName_AdditionalSources : AbstractIndexCreationTask<Product>
{
    public RVN009_Good_Products_ByName_AdditionalSources()
    {
        // OK: the helper is shipped to the server together with the index
        Map = products => from p in products
                          select new
                          {
                              Name = RVN009_ProductRules.Normalize(p.Name),
                              NeedsReorder = RVN009_ProductRules.NeedsReorder(p.UnitsInStock, p.ReorderLevel)
                          };

        AdditionalSources = new Dictionary<string, string>
        {
            {
                "RVN009_ProductRules.cs",
                @"
public static class RVN009_ProductRules
{
    public static string Normalize(string name) => name.ToLower().Trim();

    public static bool NeedsReorder(int unitsInStock, int reorderLevel) => unitsInStock <= reorderLevel;
}
"
            }
        };
    }
}
