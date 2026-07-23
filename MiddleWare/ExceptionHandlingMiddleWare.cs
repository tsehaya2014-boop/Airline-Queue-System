using System.Net;
using System.Text.Json;

namespace AirlineQueueSystem.Web.MiddleWare;

public class ExceptionHandlingMiddleware {
    private readonly RequestDelegate _next;
private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, 
    ILogger<ExceptionHandlingMiddleware> logger)
{
_next = next;
_logger = logger;
}

public async Task InvokeAsync(HttpContext context)
{
    try {
        await _next(context);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, 
        "An unhandled exception occureed while processing {path}", 
        context.Request.Path);
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new
        {
            StatusCode = context.Response.StatusCode,
            Message = "An unexpected error occurred."
        };
        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response)
        );
    }
}
}