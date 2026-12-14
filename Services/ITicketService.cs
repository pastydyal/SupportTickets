using SupportTickets.DTOs;

namespace SupportTickets.Services;

public interface ITicketService
{
    Task<List<ExecutorDto>> GetExecutorsAsync(CancellationToken cancellationToken);

    Task<List<TicketDto>> GetExecutorTicketsAsync(
        int executorId,
        DateTime date,
        CancellationToken cancellationToken);

    Task<TicketDto?> GetTicketByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<TicketDto> CreateTicketAsync(
        CreateTicketDto dto,
        CancellationToken cancellationToken);
}