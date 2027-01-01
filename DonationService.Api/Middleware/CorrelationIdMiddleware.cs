using Serilog.Context;

namespace DonationService.Api.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        const string headerName = "X-Correlation-ID";

        var correlationId = context.Request.Headers[headerName]
            .FirstOrDefault();

        if (!Guid.TryParse(correlationId, out var parsedId))
        {
            parsedId = Guid.NewGuid();
        }

        correlationId = parsedId.ToString();


        context.Response.Headers[headerName] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}