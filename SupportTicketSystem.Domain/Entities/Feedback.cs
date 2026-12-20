namespace SupportTicketSystem.Domain.Entities;

public class Feedback(Guid ticketId, Guid userId, Guid assignedAgentId,
                      int star, string message) : BaseEntity {
	public Guid? TicketId { get; private set; }        = ticketId;
	public Guid? UserId { get; private set; }          = userId;
	public Guid? AssignedAgentId { get; private set; } = assignedAgentId;
	public int Star { get; private set; }              = ValidateStar(star);
	public string? Message { get; private set; }       = message;

	public void UpdateFeedback(int star, string message) {
		Star = ValidateStar(star);

		if (string.IsNullOrWhiteSpace(message)) {
			throw new ArgumentException("Feedback message cannot be empty.",
			                            nameof(message));
		}

		Message   = message;
		UpdatedAt = DateTime.UtcNow;
	}

	public void UpdateMessage(string message) {
		if (string.IsNullOrWhiteSpace(message)) {
			throw new ArgumentException("Feedback message cannot be empty.",
			                            nameof(message));
		}

		Message   = message;
		UpdatedAt = DateTime.UtcNow;
	}

	public void UpdateStar(int star) {
		Star      = ValidateStar(star);
		UpdatedAt = DateTime.UtcNow;
	}

	private static int ValidateStar(int star) {
		if (star < 1 || star > 5) {
			throw new ArgumentOutOfRangeException(
			    nameof(star), star, "Star rating must be between 1 and 5.");
		}

		return star;
	}
}
