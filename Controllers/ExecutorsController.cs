using Microsoft.AspNetCore.Mvc;
using SupportTickets.DTOs;
using SupportTickets.Services;

namespace SupportTickets.Controllers;

[ApiController]
[Route("api/executors")]
public class ExecutorsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public ExecutorsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    // Получить всех исполнителей
    [HttpGet]
    public async Task<ActionResult<List<ExecutorDto>>> GetExecutors(
        CancellationToken cancellationToken)
    {
        var executors = await _ticketService.GetExecutorsAsync(
            cancellationToken);

        return Ok(executors);
    }

    // Получить заявки исполнителя за определённую дату
    [HttpGet("{id}/tickets")]
    public async Task<ActionResult<List<TicketDto>>> GetExecutorTickets(
        int id,
        [FromQuery] DateTime date,
        CancellationToken cancellationToken)
    {
        try
        {
            var tickets = await _ticketService.GetExecutorTicketsAsync(
                id, date, cancellationToken);

            return Ok(tickets);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = 404,
                Title = "Исполнитель не найден",
                Detail = ex.Message
            });
        }
    }
}