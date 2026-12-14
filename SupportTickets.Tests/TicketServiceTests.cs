using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SupportTickets.Data;
using SupportTickets.DTOs;
using SupportTickets.Models;
using SupportTickets.Services;

namespace SupportTickets.Tests;

public class TicketServiceTests
{
    private static SupportDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<SupportDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SupportDbContext(options);
    }

    private static IConfiguration CreateConfiguration()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Support:MaxTicketHours"] = "8"
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    [Fact]
    public async Task CreateTicketAsync_ValidData_CreatesTicket()
    {
        await using var context = CreateContext();

        context.Executors.Add(new Executor
        {
            Id = 1,
            Name = "Иван Петров",
            Specialization = "Компьютерная техника"
        });

        await context.SaveChangesAsync();

        var service = new TicketService(context, CreateConfiguration());

        var dto = new CreateTicketDto
        {
            Topic = "Настройка компьютера",
            Priority = TicketPriority.Normal,
            ExecutorId = 1,
            Start = new DateTime(2026, 12, 16, 9, 0, 0, DateTimeKind.Utc),
            End = new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc)
        };

        var result = await service.CreateTicketAsync(dto, CancellationToken.None);

        Assert.True(result.Id > 0);
        Assert.Equal("Настройка компьютера", result.Topic);
        Assert.Equal(1, result.ExecutorId);
    }

    [Fact]
    public async Task CreateTicketAsync_OverlappingTime_ThrowsValidationException()
    {
        await using var context = CreateContext();

        context.Executors.Add(new Executor
        {
            Id = 1,
            Name = "Иван Петров",
            Specialization = "Компьютерная техника"
        });

        context.Tickets.Add(new Ticket
        {
            Id = 1,
            Topic = "Уже существующая заявка",
            Priority = TicketPriority.Normal,
            ExecutorId = 1,
            Start = new DateTime(2026, 12, 16, 9, 0, 0, DateTimeKind.Utc),
            End = new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc)
        });

        await context.SaveChangesAsync();

        var service = new TicketService(context, CreateConfiguration());

        var dto = new CreateTicketDto
        {
            Topic = "Новая заявка",
            Priority = TicketPriority.High,
            ExecutorId = 1,
            Start = new DateTime(2026, 12, 16, 9, 30, 0, DateTimeKind.Utc),
            End = new DateTime(2026, 12, 16, 10, 30, 0, DateTimeKind.Utc)
        };

        await Assert.ThrowsAsync<TicketValidationException>(
            () => service.CreateTicketAsync(dto, CancellationToken.None)
        );
    }
}
