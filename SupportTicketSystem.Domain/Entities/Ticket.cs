using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities;

public class Ticket(Guid userId, string title, string description,
                    string category, TicketStatus status,
                    TicketPriority priority) : BaseEntity {
	public Guid UserId { get; private set; } = userId;
	public Guid? AssignedAgentId { get; private set; }
	public string Title { get; private set; } = NormalizeRequiredString(title);
	public string? Description { get; private set; } = description;
	public string Category {
		get; private set;
	} = NormalizeRequiredString(category);   // category_slug, not the name of
	                                         // the category
	public TicketStatus   Status { get; private set; }   = status;
	public TicketPriority Priority { get; private set; } = priority;

	public void AssignAgent(Guid id) {
		AssignedAgentId = id;
		UpdatedAt       = DateTime.UtcNow;
	}

	public void AssignAgent(User agent) {
		AssignedAgentId = agent.Id;
		UpdatedAt       = DateTime.UtcNow;
	}

	public void UpdateCategory(string category) {
		Category  = NormalizeRequiredString(category);
		UpdatedAt = DateTime.UtcNow;
	}

	public void UpdateInformation(string title, string description) {
		Title       = NormalizeRequiredString(title);
		Description = NormalizeRequiredString(description);
		UpdatedAt   = DateTime.UtcNow;
	}

	public void UpdateInformation(string title, string description,
	                              string category) {
		Title       = NormalizeRequiredString(title);
		Description = NormalizeRequiredString(description);
		Category    = NormalizeRequiredString(category);
		UpdatedAt   = DateTime.UtcNow;
	}
}
