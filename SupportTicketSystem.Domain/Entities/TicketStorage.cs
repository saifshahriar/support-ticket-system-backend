namespace SupportTicketSystem.Domain.Entities;

public class TicketStorage(Guid ticketId, string url) : BaseEntity {
	public Guid   TicketId { get; private set; } = ticketId;
	public string Url { get; private set; }      = NormalizeRequiredString(url);
}
