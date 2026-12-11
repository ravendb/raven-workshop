// RVN001 - Index Map or Reduce assigned outside constructor
// https://ravendb.net/l/244GGC
//
// RavenDB builds the index definition from the Map/Reduce expressions assigned in the
// constructor. An assignment anywhere else makes the deployed definition depend on
// whether (and when) that method was called.
//
// Fix: assign Map and Reduce only in the constructor.
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.CodeAnalyzers;

public class RVN001_Bad_Products_ByName : AbstractIndexCreationTask<Product>
{
    public RVN001_Bad_Products_ByName()
    {
        Map = products => from p in products
                          select new { p.Name, p.Category };
    }

    public void AlsoIndexSupplier()
    {
        // RVN001: 'Map' is assigned outside a constructor
        Map = products => from p in products
                          select new { p.Name, p.Category, p.Supplier };
    }
}

public class RVN001_Good_Products_ByName : AbstractIndexCreationTask<Product>
{
    public RVN001_Good_Products_ByName()
    {
        // OK: the whole definition lives in the constructor
        Map = products => from p in products
                          select new { p.Name, p.Category, p.Supplier };
    }
}
