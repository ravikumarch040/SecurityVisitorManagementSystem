using System.Linq;
using System.Net;
using System.Text.Json;
using FluentValidation;

namespace VMS.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Validation failed",
                ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "An error occurred", null);
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int status, string title, object? extra)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = status;
        var traceId = context.TraceIdentifier;
        var body = new
        {
            type = "about:blank",
            title,
            status,
            detail = extra,
            traceId
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionHandlingMiddleware>();
}
