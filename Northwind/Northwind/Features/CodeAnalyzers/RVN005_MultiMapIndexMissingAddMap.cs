// RVN005 - Multi-map index has no AddMap call in any constructor
// https://ravendb.net/l/NKEYXB
//
// A multi-map index gets its definition from AddMap<T>(...) calls in the constructor.
// With none of them, the index has no definition and deploying it fails.
//
// Fix: call AddMap<T>(...) for every collection the index should cover.
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Indexes;

namespace Northwind.Features.CodeAnalyzers;

// RVN005: 'RVN005_Bad_Contacts_ByName' does not call AddMap in its constructor
public class RVN005_Bad_Contacts_ByName : AbstractMultiMapIndexCreationTask<RVN005_Bad_Contacts_ByName.Entry>
{
    public class Entry
    {
        public string Name { get; set; }
    }

    public RVN005_Bad_Contacts_ByName()
    {
        // No AddMap here...
    }
}

public class RVN005_Good_Contacts_ByName : AbstractMultiMapIndexCreationTask<RVN005_Good_Contacts_ByName.Entry>
{
    public class Entry
    {
        public string Name { get; set; }
    }

    public RVN005_Good_Contacts_ByName()
    {
        AddMap<Employee>(employees => from e in employees
                                      select new Entry { Name = e.FirstName + " " + e.LastName });

        AddMap<Company>(companies => from c in companies
                                     select new Entry { Name = c.Contact.Name });

        AddMap<Supplier>(suppliers => from s in suppliers
                                      select new Entry { Name = s.Contact.Name });
    }
}
