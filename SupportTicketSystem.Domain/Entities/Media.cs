namespace SupportTicketSystem.Domain.Entities;

public abstract class Media(string url) : BaseEntity {
	public string Url { get; private set; } = NormalizeRequiredString(url);

	public void Update(string url) {
		Url       = NormalizeRequiredString(url);
		UpdatedAt = DateTime.UtcNow;
	}
}
