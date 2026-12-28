using System.Text.Json;

namespace Demo.WebAPI.Middlewares
{
    public class ExceptionHandlingMiddleware( RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)//context est la requete et aussi la reponse 
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur sur {Method} {Path}", context.Request.Method, context.Request.Path);

                var (statusCode , message) = ex switch
                {
                    ArgumentException or ArgumentOutOfRangeException => (StatusCodes.Status400BadRequest, ex.Message),
                    UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, ex.Message),
                    InvalidOperationException => (StatusCodes.Status409Conflict, ex.Message),
                    _ => (StatusCodes.Status500InternalServerError, "Une erreur interne est survenue.")
                };

                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";

                var response = new { success = false, message };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
