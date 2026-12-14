using Microsoft.EntityFrameworkCore;
using SupportTickets.Data;
using SupportTickets.DTOs;
using SupportTickets.Models;

namespace SupportTickets.Services;

public class TicketService : ITicketService
{
    private readonly SupportDbContext _context;
    private readonly double _maxTicketHours;

    public TicketService(
        SupportDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _maxTicketHours = configuration.GetValue<double>(
            "Support:MaxTicketHours");
    }

    public async Task<List<ExecutorDto>> GetExecutorsAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Executors
            .Select(e => new ExecutorDto
            {
                Id = e.Id,
                Name = e.Name,
                Specialization = e.Specialization
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TicketDto>> GetExecutorTicketsAsync(
        int executorId,
        DateTime date,
        CancellationToken cancellationToken)
    {
        var executorExists = await _context.Executors
            .AnyAsync(e => e.Id == executorId, cancellationToken);

        if (!executorExists)
            throw new KeyNotFoundException("Исполнитель не найден.");

        var dayStart = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        return await _context.Tickets
            .Where(t =>
                t.ExecutorId == executorId &&
                t.Start < dayEnd &&
                t.End > dayStart)
            .OrderBy(t => t.Start)
            .Select(t => new TicketDto
            {
                Id = t.Id,
                Topic = t.Topic,
                Priority = t.Priority,
                ExecutorId = t.ExecutorId,
                ExecutorName = t.Executor!.Name,
                Start = t.Start,
                End = t.End
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketDto?> GetTicketByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Tickets
            .Where(t => t.Id == id)
            .Select(t => new TicketDto
            {
                Id = t.Id,
                Topic = t.Topic,
                Priority = t.Priority,
                ExecutorId = t.ExecutorId,
                ExecutorName = t.Executor!.Name,
                Start = t.Start,
                End = t.End
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TicketDto> CreateTicketAsync(
        CreateTicketDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Topic))
            throw new TicketValidationException("Тема заявки обязательна.");

        if (dto.Topic.Length > 200)
            throw new TicketValidationException(
                "Тема заявки не должна превышать 200 символов.");

        if (!Enum.IsDefined(typeof(TicketPriority), dto.Priority))
            throw new TicketValidationException("Некорректный приоритет.");

        if (dto.End <= dto.Start)
            throw new TicketValidationException(
                "Время окончания должно быть позже времени начала.");

        var duration = (dto.End - dto.Start).TotalHours;

        if (duration > _maxTicketHours)
            throw new TicketValidationException(
                $"Продолжительность заявки не должна превышать {_maxTicketHours} часов.");

        var executorExists = await _context.Executors
            .AnyAsync(e => e.Id == dto.ExecutorId, cancellationToken);

        if (!executorExists)
            throw new KeyNotFoundException("Исполнитель не найден.");

        var hasOverlap = await _context.Tickets.AnyAsync(t =>
            t.ExecutorId == dto.ExecutorId &&
            t.Start < dto.End &&
            dto.Start < t.End,
            cancellationToken);

        if (hasOverlap)
            throw new TicketValidationException(
                "У исполнителя уже есть заявка на это время.");

        var ticket = new Ticket
        {
            Topic = dto.Topic.Trim(),
            Priority = dto.Priority,
            ExecutorId = dto.ExecutorId,
            Start = dto.Start,
            End = dto.End
        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync(cancellationToken);

        return await GetTicketByIdAsync(ticket.Id, cancellationToken)
            ?? throw new InvalidOperationException(
                "Не удалось получить созданную заявку.");
    }
}