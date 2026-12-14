using SupportTickets.Models;

namespace SupportTickets.DTOs;

public class CreateTicketDto
{
    public string Topic { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; }

    public int ExecutorId { get; set; }

    public DateTime Start { get; set; }

    public DateTime End { get; set; }
}