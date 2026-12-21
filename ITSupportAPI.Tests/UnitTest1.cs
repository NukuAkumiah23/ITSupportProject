using System.ComponentModel.DataAnnotations;
using ITSupportAPI.Data;
using ITSupportAPI.DTOs;
using ITSupportAPI.Models;
using ITSupportAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ITSupportAPI.Tests;

public class TicketServiceTests
{
    private static TicketService CreateService(out AppDbContext context)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new AppDbContext(options);

        return new TicketService(
            context,
            NullLogger<TicketService>.Instance);
    }

    private static CreateTicketRequest ValidRequest()
    {
        return new CreateTicketRequest
        {
            Title = "Laptop not working",
            Description = "The staff laptop does not start.",
            Category = TicketCategory.Hardware,
            Priority = TicketPriority.High,
            RequesterEmail = "staff@example.com"
        };
    }

    [Fact]
    public async Task CreateTicket_ShouldSetDefaultStatusToOpen()
    {
        var service = CreateService(out var context);
        using (context)
        {
            var result = await service.CreateTicketAsync(ValidRequest());

            Assert.Equal(TicketStatus.Open, result.Status);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.True(result.CreatedAtUtc != default);
            Assert.Equal(result.CreatedAtUtc, result.UpdatedAtUtc);
        }
    }

    [Fact]
    public void CreateTicketRequest_ShouldRejectInvalidEmail()
    {
        var request = ValidRequest();
        request.RequesterEmail = "invalid-email";

        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(request);

        var isValid = Validator.TryValidateObject(
            request,
            validationContext,
            validationResults,
            validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(validationResults,
            result => result.MemberNames.Contains("RequesterEmail"));
    }

    [Fact]
    public void CreateTicketRequest_ShouldRejectShortTitle()
    {
        var request = ValidRequest();
        request.Title = "PC";

        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(request);

        var isValid = Validator.TryValidateObject(
            request,
            validationContext,
            validationResults,
            validateAllProperties: true);

        Assert.False(isValid);
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
    [InlineData(TicketStatus.Open, TicketStatus.Closed)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Open)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Closed)]
    [InlineData(TicketStatus.Resolved, TicketStatus.InProgress)]
    public async Task UpdateTicketStatus_ShouldAllowValidTransitions(
        TicketStatus initialStatus,
        TicketStatus newStatus)
    {
        var service = CreateService(out var context);
        using (context)
        {
            var ticket = new SupportTicket
            {
                Title = "Laptop not working",
                Description = "The staff laptop does not start.",
                Category = TicketCategory.Hardware,
                Priority = TicketPriority.High,
                Status = initialStatus,
                RequesterEmail = "staff@example.com"
            };

            context.SupportTickets.Add(ticket);
            await context.SaveChangesAsync();

            var result = await service.UpdateTicketStatusAsync(
                ticket.Id,
                newStatus);

            Assert.NotNull(result);
            Assert.Equal(newStatus, result.Status);
        }
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.Resolved)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Closed)]
    [InlineData(TicketStatus.Closed, TicketStatus.Open)]
    public async Task UpdateTicketStatus_ShouldRejectInvalidTransitions(
        TicketStatus initialStatus,
        TicketStatus newStatus)
    {
        var service = CreateService(out var context);
        using (context)
        {
            var ticket = new SupportTicket
            {
                Title = "Laptop not working",
                Description = "The staff laptop does not start.",
                Category = TicketCategory.Hardware,
                Priority = TicketPriority.High,
                Status = initialStatus,
                RequesterEmail = "staff@example.com"
            };

            context.SupportTickets.Add(ticket);
            await context.SaveChangesAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.UpdateTicketStatusAsync(
                    ticket.Id,
                    newStatus));
        }
    }

    [Fact]
    public async Task GetTicketById_ShouldReturnNullForUnknownTicket()
    {
        var service = CreateService(out var context);
        using (context)
        {
            var result = await service.GetTicketByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }
    }
}
