namespace SupportTickets.Services;

public class TicketValidationException : Exception
{
    public TicketValidationException(string message)
        : base(message)
    {
    }
}