// Suppressing RavenDB analyzer diagnostics
//
// Some rules (RVN012, RVN013, RVN014) point at code that is usually, but not always,
// worth changing. When you have checked and the code is fine, say so explicitly, with
// a short reason, so the next reader does not have to check again:
//
//   1. #pragma warning disable/restore RVNxxx  - for a few lines
//   2. [SuppressMessage("Usage", "RVNxxx")]    - for a whole method or class
//   3. .editorconfig                           - to change the severity for a folder or project
//                                                (see .editorconfig in this folder and README.md)
//
// #pragma and [SuppressMessage] work for any severity, so they also apply to the
// shipped Info default.
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Northwind.Models.Entity;
using Raven.Client.Documents.Session;

namespace Northwind.Features.CodeAnalyzers;

public static class Suppressing
{
    public static List<Category> WithPragma(IDocumentSession session)
    {
        // Categories is a small, fixed lookup collection (8 documents), so loading all of them is intended.
#pragma warning disable RVN013 // unbounded on purpose: tiny lookup collection
        return session.Query<Category>()
            .ToList();
#pragma warning restore RVN013
    }

    [SuppressMessage("Usage", "RVN012:Batch independent session operations using the lazy API",
        Justification = "Rarely used admin screen; two round-trips are fine here.")]
    public static void WithAttribute(IDocumentSession session, string employeeId, string companyId)
    {
        var employee = session.Load<Employee>(employeeId);
        var company = session.Load<Company>(companyId);
    }
}
