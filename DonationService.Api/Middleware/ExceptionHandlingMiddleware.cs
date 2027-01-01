using System.Net;
using DonationService.Api.Common.Responses;

namespace DonationService.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred");

            if (context.Response.HasStarted)
            {
                throw;
            }

            var correlationId =
                context.Response.Headers["X-Correlation-ID"].ToString();

            context.Response.Clear();

            if (!string.IsNullOrEmpty(correlationId))
            {
                context.Response.Headers["X-Correlation-ID"] =
                    correlationId;
            }

            context.Response.StatusCode =
                (int)HttpStatusCode.InternalServerError;

            var response = ApiResponse<object>.FailureResponse(
                "An unexpected error occurred.");

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}