// RVN011 - Use batch.OpenSession inside a subscription Run delegate
// https://ravendb.net/l/P13F9F
//
// Inside a subscription worker's Run delegate, open sessions from the batch
// (batch.OpenSession() / batch.OpenAsyncSession()), not from the document store.
// The batch session talks to the subscription's database and node through the worker's
// request executor, and already holds the batch's documents and includes.
// A store session has none of that.
//
// Fix: replace store.OpenSession() with batch.OpenSession().
// Code fix available: Alt+Enter (Rider) / Ctrl+. (Visual Studio) on the squiggle.
using System;
using System.Threading.Tasks;
using Northwind.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Subscriptions;

namespace Northwind.Features.CodeAnalyzers;

public class RVN011_OrderProcessed
{
    public string Id { get; set; }
    public string OrderId { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public class RVN011_SubscriptionStoreOpenSession
{
    private readonly IDocumentStore _store;

    public RVN011_SubscriptionStoreOpenSession(IDocumentStore store)
    {
        _store = store;
    }

    public Task Bad(SubscriptionWorker<Order> worker)
    {
        return worker.Run(batch =>
        {
            // RVN011: 'OpenSession' is called on an IDocumentStore inside a subscription Run lambda
            using var session = _store.OpenSession();
            foreach (var item in batch.Items)
                session.Store(new RVN011_OrderProcessed { OrderId = item.Id, ProcessedAt = DateTime.UtcNow });
            session.SaveChanges();
        });
    }

    public Task BadAsync(SubscriptionWorker<Order> worker)
    {
        return worker.Run(async batch =>
        {
            // RVN011: 'OpenAsyncSession' is called on an IDocumentStore inside a subscription Run lambda
            using var session = _store.OpenAsyncSession();
            foreach (var item in batch.Items)
                await session.StoreAsync(new RVN011_OrderProcessed { OrderId = item.Id, ProcessedAt = DateTime.UtcNow });
            await session.SaveChangesAsync();
        });
    }

    public Task Good(SubscriptionWorker<Order> worker)
    {
        return worker.Run(batch =>
        {
            // OK: the session comes from the batch
            using var session = batch.OpenSession();
            foreach (var item in batch.Items)
                session.Store(new RVN011_OrderProcessed { OrderId = item.Id, ProcessedAt = DateTime.UtcNow });
            session.SaveChanges();
        });
    }
}
