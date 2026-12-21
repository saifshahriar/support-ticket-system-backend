namespace SupportTicketSystem.Domain.Entities;

public class TicketStorage(Guid ticketId, string url) : Media
(url) {
	public Guid TicketId { get; private set; } = ticketId;
}
