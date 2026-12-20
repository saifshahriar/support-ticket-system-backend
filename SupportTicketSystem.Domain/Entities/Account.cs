using SupportTicketSystem.Domain.Enums;
namespace SupportTicketSystem.Domain.Entities;

public class Account(Guid userId, AccountProvider provider,
                     string providerAccountId, string passwordHash) :
    BaseEntity {
	public Guid            UserId { get; private set; }   = userId;
	public AccountProvider Provider { get; private set; } = provider;
	public string          ProviderAccountId {
		get; private set;
	} = NormalizeRequiredString(providerAccountId);
	public string PasswordHash {
		get; private set;
	} = string.IsNullOrWhiteSpace(passwordHash)
	      ? throw new ArgumentException(
	            "Password hash cannot be empty or whitespace.")
	      : passwordHash;
}
