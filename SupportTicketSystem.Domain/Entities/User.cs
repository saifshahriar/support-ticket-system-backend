namespace SupportTicketSystem.Domain.Entities;

public class User : BaseEntity {
	public User() :
	    this(Guid.Empty, string.Empty, string.Empty, string.Empty,
		     string.Empty) {}

	public User(Guid id, string firstName, string lastName, string email,
	            string passwordHash) : base(id) {
		FirstName    = firstName;
		LastName     = lastName;
		Email        = email;
		PasswordHash = passwordHash;
	}

	public string FirstName { get; set; }    = string.Empty;
	public string LastName { get; set; }     = string.Empty;
	public string Email { get; set; }        = string.Empty;
	public string PasswordHash { get; set; } = string.Empty;

	public override string DescribeRecord() {
		return $"{base.DescribeRecord()}\nUser: FirstName: {FirstName}, LastName: {LastName}, Email: {Email}";
	}
}
