using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using NorthwindApi.Models.Entity;
using Raven.Client.Documents;
using Raven.Client.Documents.Attachments;
using Raven.Client.Documents.Operations.Attachments;

namespace NorthwindApi.Controllers;

[ApiController]
[Route("[controller]")]
public class EmployeesController(IDocumentStore store) : ControllerBase
{
    [HttpGet]
    public IEnumerable<Employee> Get()
    {
        using var session = store.OpenSession();

        return session.Query<Employee>().ToArray();
    }

    // GET /employees/8-A/attachments/photo.jpg
    //
    // Gives an attachment a public URL, so that a browser can show it with <img src="...">.
    // The browser never talks to RavenDB: the database stays behind the API, with its
    // address and certificate private. The API streams the attachment from RavenDB into
    // the response without buffering it in memory.
    [HttpGet("{id}/attachments/{name}")]
    public async Task<IActionResult> GetAttachment(string id, string name)
    {
        var docId = $"employees/{id}";
        var operation = new GetAttachmentOperation(docId, name, AttachmentType.Document, changeVector: null);

        // No session is needed for one operation that is sent.
        AttachmentResult? attachment = await store.Operations.SendAsync(operation, token: HttpContext.RequestAborted);
        if (attachment == null)
            return NotFound();

        // The stream is read after this method returns, when ASP.NET Core writes the
        // response, so the attachment is disposed only once the request has finished.
        HttpContext.Response.RegisterForDispose(attachment);

        AttachmentDetails details = attachment.Details;

        // The hash changes whenever the content does, which makes it a good ETag.
        // A browser that sends it back in If-None-Match gets 304 Not Modified.
        var etag = new EntityTagHeaderValue($"\"{details.Hash}\"");

        string contentType = string.IsNullOrEmpty(details.ContentType) ? "application/octet-stream" : details.ContentType;

        return File(attachment.Stream, contentType, lastModified: null, entityTag: etag);
    }
}