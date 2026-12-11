// RVN006 - Multi-map index uses only a single AddMap
// https://ravendb.net/l/KZTWYV
//
// A multi-map base class is meant for indexing several collections together. With a
// single AddMap, a regular AbstractIndexCreationTask<T> is simpler and says what it does.
//
// Fix: add the other AddMap<T>(...) calls, or derive from AbstractIndexCreationTask<T>
// and assign Map instead.
//
// Tip: Features/IndexingRelationships/Users_ByContent.cs in this workshop trips this rule too.
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.CodeAnalyzers;

// RVN006: 'RVN006_Bad_Employees_ByName' calls AddMap only once
public class RVN006_Bad_Employees_ByName : AbstractMultiMapIndexCreationTask<RVN006_Bad_Employees_ByName.Entry>
{
    public class Entry
    {
        public string Name { get; set; }
    }

    public RVN006_Bad_Employees_ByName()
    {
        AddMap<Employee>(employees => from e in employees
                                      select new Entry { Name = e.FirstName + " " + e.LastName });
    }
}

public class RVN006_Good_Employees_ByName : AbstractIndexCreationTask<Employee, RVN006_Good_Employees_ByName.Entry>
{
    public class Entry
    {
        public string Name { get; set; }
    }

    public RVN006_Good_Employees_ByName()
    {
        // OK: one collection, one Map
        Map = employees => from e in employees
                           select new Entry { Name = e.FirstName + " " + e.LastName };
    }
}
