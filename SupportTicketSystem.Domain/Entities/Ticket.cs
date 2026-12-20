using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities;

public class Ticket(Guid userId, Guid assignedAgentId, string title,
                    string description, string category, TicketStatus status,
                    TicketPriority priority) : BaseEntity {
	public Guid UserId { get; private set; }           = userId;
	public Guid? AssignedAgentId { get; private set; } = assignedAgentId;
	public string Title { get; private set; } = NormalizeRequiredString(title);
	public string? Description { get; private set; } = description;
	public string Category {
		get; private set;
	} = NormalizeRequiredString(category);   // category_slug, not the name of
	                                         // the category
	public TicketStatus   Status { get; private set; }   = status;
	public TicketPriority Priority { get; private set; } = priority;
}
