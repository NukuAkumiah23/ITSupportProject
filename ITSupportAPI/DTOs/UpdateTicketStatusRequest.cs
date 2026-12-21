using System.ComponentModel.DataAnnotations;
using ITSupportAPI.Models;

namespace ITSupportAPI.DTOs;

public class UpdateTicketStatusRequest
{
    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus Status { get; set; }
}
