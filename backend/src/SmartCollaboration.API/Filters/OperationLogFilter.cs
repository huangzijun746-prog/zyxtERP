using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Filters;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Services;

namespace SmartCollaboration.API.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class OperationLogAttribute : ActionFilterAttribute
{
    public string Module { get; set; } = "";
    public string Action { get; set; } = "";

    private Stopwatch? _stopwatch;

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        _stopwatch = Stopwatch.StartNew();
        var executedContext = await next();

        var logQueue = executedContext.HttpContext.RequestServices.GetRequiredService<IOperationLogQueue>();
        var httpContext = executedContext.HttpContext;

        var userIdStr = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        long? userId = userIdStr != null ? long.Parse(userIdStr) : null;

        var requestBody = "";
        if (executedContext.HttpContext.Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase)
            || executedContext.HttpContext.Request.Method.Equals("PUT", StringComparison.OrdinalIgnoreCase))
        {
            var bodyArgs = context.ActionArguments.Values.FirstOrDefault();
            if (bodyArgs != null)
            {
                try
                {
                    requestBody = JsonSerializer.Serialize(bodyArgs, new JsonSerializerOptions
                    {
                        MaxDepth = 3,
                        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                    });
                    if (requestBody.Length > 2000) requestBody = requestBody[..2000];
                }
                catch { }
            }
        }

        var log = new OperationLog
        {
            UserId = userId,
            Username = httpContext.User.FindFirst(ClaimTypes.Name)?.Value,
            Module = Module,
            Action = Action,
            Description = $"{Module}-{Action}",
            RequestUrl = $"{httpContext.Request.Method} {httpContext.Request.Path}{httpContext.Request.QueryString}",
            RequestMethod = httpContext.Request.Method,
            RequestBody = requestBody.Length > 0 ? requestBody : null,
            IpAddress = httpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = httpContext.Request.Headers["User-Agent"].FirstOrDefault(),
            ElapsedMs = (int)(_stopwatch?.ElapsedMilliseconds ?? 0),
            IsSuccess = executedContext.Exception == null,
            ErrorMessage = executedContext.Exception?.Message,
            CreatedAt = DateTime.UtcNow
        };

        logQueue.Enqueue(log);
        await Task.CompletedTask;
    }
}
