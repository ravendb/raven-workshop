// RVN004 - AbstractIndexCreationTask subclass is missing a Map assignment
// https://ravendb.net/l/DEIJZG
//
// An index without a Map has no definition. It compiles, but deploying it fails.
//
// Fix: assign Map in the constructor.
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.CodeAnalyzers;

// RVN004: 'RVN004_Bad_Employees_ByName' does not assign the Map property in its constructor
public class RVN004_Bad_Employees_ByName : AbstractIndexCreationTask<Employee>
{
    public RVN004_Bad_Employees_ByName()
    {
        // Map was never written...
    }
}

public class RVN004_Good_Employees_ByName : AbstractIndexCreationTask<Employee>
{
    public RVN004_Good_Employees_ByName()
    {
        Map = employees => from e in employees
                           select new { e.FirstName, e.LastName };
    }
}
