using System.Security.Claims;
using MaintenanceApi.Dtos;
using MaintenanceApi.Models;
using MaintenanceApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _tickets;
    public TicketsController(ITicketService tickets) => _tickets = tickets;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketDto>>> List(
        [FromQuery] TicketStatus? status, CancellationToken ct)
        => Ok(await _tickets.ListAsync(status, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> Get(int id, CancellationToken ct)
    {
        var ticket = await _tickets.GetAsync(id, ct);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create(CreateTicketRequest request, CancellationToken ct)
    {
        var created = await _tickets.CreateAsync(request, ct);
        if (created is null)
            return BadRequest(new { error = "UnitId does not reference an existing unit." });
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketDto>> UpdateStatus(
        int id, UpdateTicketStatusRequest request, CancellationToken ct)
    {
        var updated = await _tickets.UpdateStatusAsync(id, request, ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpPost("{id:int}/comments")]
    public async Task<ActionResult<CommentDto>> AddComment(
        int id, AddCommentRequest request, CancellationToken ct)
    {
        var author = User.FindFirstValue(ClaimTypes.Email) ?? "unknown";
        var comment = await _tickets.AddCommentAsync(id, author, request.Body, ct);
        return comment is null ? NotFound() : Ok(comment);
    }
}
