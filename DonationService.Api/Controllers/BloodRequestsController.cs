
using DonationService.Application.Features.BloodRequests.Queries.GetAllBloodRequests;
using DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;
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
        _logger.LogInformation("fetching all blood request");

        var query = new GetAllBloodRequestsQuery();

        var requests = await _handler.Handle(
            query,
            cancellationToken);

        return Ok(requests);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateBloodRequestCommand command,
        CancellationToken cancellationToken)
    {
        // Step 1: Validate incoming command
        var validationResult = await _validator.ValidateAsync(
            command,
            cancellationToken);

        // Step 2: If validation fails, return 400 Bad Request
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                Errors = validationResult.Errors.Select(error => new
                {
                    Property = error.PropertyName,
                    Message = error.ErrorMessage
                })
            });
        }

        // Temporary development user ID
        var requesterUserId = Guid.Parse(
            "11111111-1111-1111-1111-111111111111");

        // Step 3: Execute command handler
        var requestId = await _createHandler.Handle(
            command,
            requesterUserId,
            cancellationToken);

        // Step 4: Return successful response
        return CreatedAtAction(
            nameof(GetAll),
            new { id = requestId },
            new { RequestId = requestId });
    }
}
