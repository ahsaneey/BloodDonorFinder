using DonationService.Application.Features.BloodRequests.Queries.GetAllBloodRequests;
using DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;
using DonationService.Api.Common.Responses;
using DonationService.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DonationService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BloodRequestsController : ControllerBase
{
    private readonly GetAllBloodRequestsHandler _handler;
    private readonly CreateBloodRequestHandler _createHandler;
    private readonly IValidator<CreateBloodRequestCommand> _validator;
    private readonly ILogger<BloodRequestsController> _logger;

    public BloodRequestsController(
        GetAllBloodRequestsHandler handler,
        CreateBloodRequestHandler createHandler,
        IValidator<CreateBloodRequestCommand> validator,
        ILogger<BloodRequestsController> logger)
    {
        _handler = handler;
        _createHandler = createHandler;
        _validator = validator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching all blood requests");

        var query = new GetAllBloodRequestsQuery();

        var requests = await _handler.Handle(
            query,
            cancellationToken);

        return Ok(
            ApiResponse<List<BloodRequest>>.SuccessResponse(
                requests,
                "Blood requests retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateBloodRequestCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(
            command,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(error => new
            {
                Property = error.PropertyName,
                Message = error.ErrorMessage
            }).ToList();

            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Validation failed",
                Data = errors
            });
        }

        // Temporary development user ID
        var requesterUserId = Guid.Parse(
            "11111111-1111-1111-1111-111111111111");

        var requestId = await _createHandler.Handle(
            command,
            requesterUserId,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<object>.SuccessResponse(
                new { RequestId = requestId },
                "Blood request created successfully"));
    }
    
}