using Microsoft.AspNetCore.Mvc;
using SupportTickets.DTOs;
using SupportTickets.Services;

namespace SupportTickets.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    // Получить заявку по ID
    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> GetTicket(
        int id,
        CancellationToken cancellationToken)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(
            id, cancellationToken);

        if (ticket == null)
            return NotFound(new ProblemDetails
            {
                Status = 404,
                Title = "Заявка не найдена"
            });

        return Ok(ticket);
    }

    // Создать заявку
    [HttpPost]
    public async Task<ActionResult<TicketDto>> CreateTicket(
        CreateTicketDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var ticket = await _ticketService.CreateTicketAsync(
                dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetTicket),
                new { id = ticket.Id },
                ticket);
        }
        catch (TicketValidationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "Ошибка проверки заявки",
                Detail = ex.Message
            });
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