namespace SupportTicketSystem.Domain.Entities;

public abstract class BaseEntity {
	public Guid     Id { get; private set; }        = Guid.CreateVersion7();
	public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
	public DateTime? UpdatedAt { get; protected set; }

	public static string NormalizeRequiredString(string value) {
		ArgumentException.ThrowIfNullOrWhiteSpace(value);
		return value.Trim();
	}

	public virtual string
	DescribeRecord() => $"BaseEntity: {Id}\nCreatedAt: {CreatedAt}\nUpdatedAt: {UpdatedAt}";
}
