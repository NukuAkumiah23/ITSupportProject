using System.ComponentModel.DataAnnotations;
using ITSupportAPI.Models;

namespace ITSupportAPI.DTOs;

public class CreateTicketRequest
{
    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [EnumDataType(typeof(TicketCategory))]
    public TicketCategory Category { get; set; }

    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority Priority { get; set; }

    [Required]
    [EmailAddress]
    public string RequesterEmail { get; set; } = string.Empty;
}
