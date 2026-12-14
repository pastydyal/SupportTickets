namespace SupportTickets.Models;

public class Ticket
{
    public int Id { get; set; }

    public string Topic { get; set; } = string.Empty;

    public TicketPriority Priority { get; set; }

    public int ExecutorId { get; set; }

    public Executor? Executor { get; set; }

    public DateTime Start { get; set; }

    public DateTime End { get; set; }
}