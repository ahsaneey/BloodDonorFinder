using DonationService.Api.Common.Responses;

namespace DonationService.Api.Extensions;

public static class MiddlewareExtensions
{
    public static WebApplication UseStandardStatusCodePages(
        this WebApplication app)
    {
        app.UseStatusCodePages(async context =>
        {
            var response = context.HttpContext.Response;

            var message = response.StatusCode switch
            {
                400 => "Bad request.",
                401 => "Unauthorized access.",
                403 => "Access forbidden.",
                404 => "Resource not found.",
                405 => "Method not allowed.",
                415 => "Unsupported media type.",
                429 => "Too many requests.",
                500 => "An unexpected error occurred.",
                _ => "Request failed."
            };

            await response.WriteAsJsonAsync(
                ApiResponse<object>.FailureResponse(message));
        });

        return app;
    }
}