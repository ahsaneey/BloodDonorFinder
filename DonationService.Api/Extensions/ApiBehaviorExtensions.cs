using DonationService.Api.Common.Responses;
using Microsoft.AspNetCore.Mvc;

namespace DonationService.Api.Extensions;

public static class ApiBehaviorExtensions
{
    public static IServiceCollection AddApiConfiguration(
        this IServiceCollection services)
    {
        services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(x => x.Value != null &&
                                    x.Value.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors.Select(error => new
                        {
                            Property = x.Key,
                            Message = "Invalid or missing value."
                        }))
                        .ToList();

                    var response = new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Data = errors
                    };

                    return new BadRequestObjectResult(response);
                };
            });

        return services;
    }
}