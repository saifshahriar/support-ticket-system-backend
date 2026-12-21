using System.Text.Json;
using static SupportTicketSystem.Domain.Entities.BaseEntity;

namespace SupportTicketSystem.Domain.Entities;

public class TicketHistory(Guid id, Guid ticketId, Guid actorId, string action,
                           JsonDocument oldValue, JsonDocument newValue) {
	public Guid Id { get; private set; }       = id;
	public Guid TicketId { get; private set; } = ticketId;
	public Guid? ActorId { get; private set; } = actorId;
	public string Action { get; private set; } =
	    NormalizeRequiredString(action);
	public JsonDocument? OldValue { get; private set; } = oldValue;
	public JsonDocument? NewValue { get; private set; } = newValue;
	public DateTime RecordedAt { get; private set; }    = DateTime.UtcNow;
}
