using ITSupportAPI.DTOs;
using ITSupportAPI.Models;
using ITSupportAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ITSupportAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> CreateTicket(
        [FromBody] CreateTicketRequest request)
    {
        var ticket = await _ticketService.CreateTicketAsync(request);

        return CreatedAtAction(
            nameof(GetTicketById),
            new { id = ticket.Id },
            ticket);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetTickets(
        [FromQuery] TicketStatus? status,
        [FromQuery] TicketPriority? priority)
    {
        var tickets = await _ticketService.GetTicketsAsync(status, priority);

        return Ok(tickets);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TicketResponse>> GetTicketById(Guid id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);

        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<TicketResponse>> UpdateTicketStatus(
        Guid id,
        [FromBody] UpdateTicketStatusRequest request)
    {
        try
        {
            var ticket = await _ticketService.UpdateTicketStatusAsync(
                id,
                request.Status);

            if (ticket is null)
            {
                return NotFound();
            }

            return Ok(ticket);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(
                title: "Invalid ticket status transition",
                detail: ex.Message,
                statusCode: StatusCodes.Status409Conflict);
        }
    }
}
