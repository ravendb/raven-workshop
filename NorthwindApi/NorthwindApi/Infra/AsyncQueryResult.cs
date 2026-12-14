using Microsoft.AspNetCore.Mvc;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

namespace NorthwindApi.Infra;

public class AsyncQueryResult<T>(IAsyncDocumentSession session, IAsyncDocumentQuery<T> query) : IActionResult
{
    public async Task ExecuteResultAsync(ActionContext context)
    {
        using (session)
        {
            var response = context.HttpContext.Response;
            response.ContentType = "application/json";
            await query.ToStreamAsync(response.Body, context.HttpContext.RequestAborted);
        }
    }
}