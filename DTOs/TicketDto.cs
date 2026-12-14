using SupportTickets.Models;

namespace SupportTickets.DTOs;

public class TicketDto
{
    public int Id { get; set; }

    public string Topic { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; }

    public int ExecutorId { get; set; }

    public string ExecutorName { get; set; } = string.Empty;

    public DateTime Start { get; set; }

    public DateTime End { get; set; }
}