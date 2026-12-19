using Serilog;

namespace Meleh.UI.Middleware;

public class FileLogger(RequestDelegate next, Serilog.ILogger logger)
{
    public async Task Invoke(HttpContext context)
    {
        try { await next(context); }
        catch
        {
            Write(context, StatusCodes.Status500InternalServerError);
            throw;
        }
        Write(context, context.Response.StatusCode);
    }

    private void Write(HttpContext context, int code)
    {
        if (code / 100 != 2)
            logger.Information("---> request {Url} returns {StatusCode}",
                context.Request.PathBase + context.Request.Path, code);
    }
}

public static class FileLoggerExtensions
{
    public static IApplicationBuilder UseFileLogger(this IApplicationBuilder app)
        => app.UseMiddleware<FileLogger>();
}
