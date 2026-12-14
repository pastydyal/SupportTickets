namespace SupportTickets.Models;

public class Executor
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public List<Ticket> Tickets { get; set; } = new();
}