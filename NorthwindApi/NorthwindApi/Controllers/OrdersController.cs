using Microsoft.AspNetCore.Mvc;
using NorthwindApi.Infra;
using NorthwindApi.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

namespace NorthwindApi.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController(IDocumentStore store) : ControllerBase
{
    [HttpGet]
    public AsyncQueryResult<Order> Get()
    {
        IAsyncDocumentSession session = store.OpenAsyncSession();

        var query = session.Advanced.AsyncDocumentQuery<Order>(collectionName: "Orders");

        return new AsyncQueryResult<Order>(session, query);
    }
}