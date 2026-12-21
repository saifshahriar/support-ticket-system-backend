using SupportTicketSystem.Domain.Enums;
using static SupportTicketSystem.Domain.Entities.BaseEntity;

namespace SupportTicketSystem.Domain.Entities;

public class Notification(Guid ticketId, Guid userId, string message,
                          NotificationType type) {
	public Guid   Id { get; private set; }       = Guid.CreateVersion7();
	public Guid   TicketId { get; private set; } = ticketId;
	public Guid   UserId { get; private set; }   = userId;
	public string Message { get; private set; } =
	    NormalizeRequiredString(message);
	public NotificationType Type { get; private set; }      = type;
	public bool             IsRead { get; private set; }    = false;
	public DateTime         CreatedAt { get; private set; } = DateTime.UtcNow;
	public DateTime? ReadAt { get; private set; }

	public void MarkAsRead() {
		if (IsRead) {
			throw new InvalidOperationException(
			    $"Notification was already read at {ReadAt}.");
		}

		IsRead = true;
		ReadAt = DateTime.UtcNow;
	}
}
