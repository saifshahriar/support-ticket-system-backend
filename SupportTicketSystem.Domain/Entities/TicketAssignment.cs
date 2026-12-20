namespace SupportTicketSystem.Domain.Entities;

public class TicketAssignment(Guid id, Guid ticketId, Guid agentId,
                              Guid assignedBy) {
	public Guid Id { get; private set; }             = id;
	public Guid TicketId { get; private set; }       = ticketId;
	public Guid AgentId { get; private set; }        = agentId;
	public Guid? AssignedBy { get; private set; }    = assignedBy;
	public DateTime AssignedAt { get; private set; } = DateTime.UtcNow;
	public DateTime? AcceptedAt { get; private set; }
	public DateTime? RejectedAt { get; private set; }
	public DateTime? EndedAt { get; private set; }

	public void Accept() {
		if (AcceptedAt != null) {
			throw new InvalidOperationException(
			    $"Already accepted this assinment at {AcceptedAt}");
		}
		AcceptedAt = DateTime.Now;
	}

	public void Reject() {
		if (RejectedAt != null) {
			throw new InvalidOperationException(
			    $"Already rejected this assinment at {RejectedAt}");
		}
		RejectedAt = DateTime.Now;
	}

	public void End() {
		if (EndedAt != null) {
			throw new InvalidOperationException(
			    $"Already ended this assinment at {EndedAt}");
		}
		EndedAt = DateTime.Now;
	}
}
