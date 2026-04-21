using System.Text.Json;
using ChallengeBG.Shared.Common;

namespace ChallengeBG.Shared.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            
            var result = ServiceResult<object>.Failure("Error interno del servidor", 500);
            await context.Response.WriteAsync(JsonSerializer.Serialize(result));
        }
    }
}