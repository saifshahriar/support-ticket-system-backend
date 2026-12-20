using static SupportTicketSystem.Domain.Entities.BaseEntity;

namespace SupportTicketSystem.Domain.Entities;

public class TicketCategory(string slug, string categoryTitle,
                            string description) {
	public string Slug { get; private set; } = NormalizeRequiredString(slug);
	public string CategoryTitle { get; private set; } =
	    NormalizeRequiredString(categoryTitle);
	public string? Description { get; private set; } = description;
	public DateTime CreatedAt { get; private set; }  = DateTime.UtcNow;
	public DateTime UpdatedAt { get; private set; }

	public void UpdateDescription(string description) {
		Description = NormalizeRequiredString(description);
		UpdatedAt   = DateTime.UtcNow;
	}
}
