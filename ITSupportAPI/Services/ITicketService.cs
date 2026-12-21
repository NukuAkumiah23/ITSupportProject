using ITSupportAPI.DTOs;
using ITSupportAPI.Models;

namespace ITSupportAPI.Services;

public interface ITicketService
{
    Task<TicketResponse> CreateTicketAsync(CreateTicketRequest request);

    Task<IEnumerable<TicketResponse>> GetTicketsAsync(
        TicketStatus? status,
        TicketPriority? priority);

    Task<TicketResponse?> GetTicketByIdAsync(Guid id);

    Task<TicketResponse?> UpdateTicketStatusAsync(
        Guid id,
        TicketStatus newStatus);
}
