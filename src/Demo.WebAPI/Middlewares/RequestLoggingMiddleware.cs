using System.Diagnostics;

namespace Demo.WebAPI.Middlewares;

public class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();// chronometre 

        await next(context);

        sw.Stop();
        logger.LogInformation(
            "HTTP {Method} {Path} => {StatusCode} en {ElapsedMs} ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            sw.ElapsedMilliseconds);
    }
}