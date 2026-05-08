using FileLoader;

namespace CloudFin_TestProject.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "FileLoader error (code {Code})", ex.StatusCode);
            await Write(context, ex.StatusCode == 1 ? 404 : 400, ex.Message);
        }
        catch (Exception ex) when (ex is ArgumentException || ex.GetType() == typeof(Exception))
        {
            _logger.LogWarning(ex, "Loader error");
            var notFound = ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase);
            await Write(context, notFound ? 404 : 400, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await Write(context, 500, "An unexpected error occurred.");
        }
    }

    private static Task Write(HttpContext ctx, int status, string message)
    {
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";
        return ctx.Response.WriteAsJsonAsync(new { status, message });
    }
}
