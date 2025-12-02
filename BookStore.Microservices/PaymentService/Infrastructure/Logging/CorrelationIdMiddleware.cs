using Microsoft.AspNetCore.Http;
using System.Diagnostics;

namespace PaymentService.Infrastructure.Logging;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        const string header = "X-Correlation-ID";
        if (!context.Request.Headers.ContainsKey(header))
        {
            context.Request.Headers[header] = Activity.Current?.Id ?? Guid.NewGuid().ToString();
        }
        context.Response.Headers[header] = context.Request.Headers[header].ToString();
        await _next(context);
    }
}
