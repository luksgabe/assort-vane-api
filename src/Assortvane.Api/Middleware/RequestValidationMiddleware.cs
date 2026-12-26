using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.Metadata;

namespace Assortvane.Api.Middleware;

public class RequestValidationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var body = context.GetEndpoint()?.Metadata.GetMetadata<IAcceptsMetadata>();
        if (body is { IsOptional: false } &&
            (context.Request.ContentLength == 0 || !context.Request.HasJsonContentType()))
        {
            await RejectAsync(context, "A JSON body is required.");
            return;
        }

        try
        {
            // Let endpoint binding read the stream once and report JSON errors here.
            await next(context);
        }
        catch (BadHttpRequestException ex) when (!context.Response.HasStarted && ex.StatusCode == 400)
        {
            await RejectAsync(context, "The request contains missing or invalid values.");
        }
        catch (ValidationException ex) when (!context.Response.HasStarted)
        {
            await RejectAsync(context, ex.Message);
        }
    }

    private static Task RejectAsync(HttpContext context, string detail) =>
        Results.Problem(statusCode: 400, title: "Invalid request", detail: detail).ExecuteAsync(context);
}
