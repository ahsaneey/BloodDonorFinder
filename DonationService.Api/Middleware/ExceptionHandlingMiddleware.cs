using System.Net;
using DonationService.Api.Common.Responses;
using DonationService.Application.Exceptions;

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
            var (statusCode, message) = ex switch
            {
                NotFoundException =>
                    (HttpStatusCode.NotFound, ex.Message),

                ConflictException =>
                    (HttpStatusCode.Conflict, ex.Message),

                _ => (
                    HttpStatusCode.InternalServerError,
                    "An unexpected error occurred.")
            };

            if (statusCode == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(
                    ex, "An unexpected error occurred");
            }
            else
            {
                _logger.LogWarning(
                    "Request failed with status {StatusCode}: {Message}",
                    (int)statusCode,
                    message);
            }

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

            context.Response.StatusCode = (int)statusCode;

            var response =
                ApiResponse<object>.FailureResponse(message);

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}