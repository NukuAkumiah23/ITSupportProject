using ITSupportAPI.Data;
using ITSupportAPI.DTOs;
using ITSupportAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ITSupportAPI.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TicketService> _logger;

    public TicketService(
        AppDbContext context,
        ILogger<TicketService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<TicketResponse> CreateTicketAsync(
        CreateTicketRequest request)
    {
        var now = DateTime.UtcNow;

        var ticket = new SupportTicket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Category = request.Category,
            Priority = request.Priority,
            RequesterEmail = request.RequesterEmail.Trim(),
            Status = TicketStatus.Open,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _context.SupportTickets.Add(ticket);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Support ticket {TicketId} was created.",
            ticket.Id);

        return MapToResponse(ticket);
    }

    public async Task<IEnumerable<TicketResponse>> GetTicketsAsync(
        TicketStatus? status,
        TicketPriority? priority)
    {
        var query = _context.SupportTickets.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        var tickets = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync();

        return tickets.Select(MapToResponse);
    }

    public async Task<TicketResponse?> GetTicketByIdAsync(Guid id)
    {
        var ticket = await _context.SupportTickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        return ticket is null ? null : MapToResponse(ticket);
    }

    public async Task<TicketResponse?> UpdateTicketStatusAsync(
        Guid id,
        TicketStatus newStatus)
    {
        var ticket = await _context.SupportTickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null)
        {
            return null;
        }

        if (!IsValidTransition(ticket.Status, newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot change ticket status from {ticket.Status} to {newStatus}.");
        }

        ticket.Status = newStatus;
        ticket.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Status of support ticket {TicketId} changed to {Status}.",
            ticket.Id,
            ticket.Status);

        return MapToResponse(ticket);
    }

    private static bool IsValidTransition(
        TicketStatus currentStatus,
        TicketStatus newStatus)
    {
        return currentStatus switch
        {
            TicketStatus.Open =>
                newStatus is TicketStatus.InProgress or TicketStatus.Closed,

            TicketStatus.InProgress =>
                newStatus is TicketStatus.Resolved or TicketStatus.Open,

            TicketStatus.Resolved =>
                newStatus is TicketStatus.Closed or TicketStatus.InProgress,

            TicketStatus.Closed => false,

            _ => false
        };
    }

    private static TicketResponse MapToResponse(SupportTicket ticket)
    {
        return new TicketResponse
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category,
            Priority = ticket.Priority,
            Status = ticket.Status,
            RequesterEmail = ticket.RequesterEmail,
            CreatedAtUtc = ticket.CreatedAtUtc,
            UpdatedAtUtc = ticket.UpdatedAtUtc
        };
    }
}
