using DonationService.Application.Features.BloodRequests.Queries.GetAllBloodRequests;
using DonationService.Application.Features.BloodRequests.Commands.CreateBloodRequest;
using Microsoft.AspNetCore.Mvc;

namespace DonationService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BloodRequestsController : ControllerBase
{
    private readonly GetAllBloodRequestsHandler _handler;
    private readonly CreateBloodRequestHandler _createHandler;



    public BloodRequestsController(
        GetAllBloodRequestsHandler handler,
        CreateBloodRequestHandler createHandler)
    {
        _handler = handler;
        _createHandler = createHandler;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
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
        // Temporary development user ID
        var requesterUserId = Guid.Parse(
            "11111111-1111-1111-1111-111111111111");

        var requestId = await _createHandler.Handle(
            command,
            requesterUserId,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetAll),
            new { id = requestId },
            new { RequestId = requestId });
    }
}