namespace SupportTicketSystem.Domain.Entities;

using SupportTicketSystem.Domain.Enums;

public class User(string firstName, string lastName, string handle,
                  string email, string phone) : BaseEntity {
	public string FirstName {
		get; private set;
	} = NormalizeRequiredString(firstName);
	public string LastName {
		get; private set;
	} = NormalizeRequiredString(lastName);
	public string Handle {
		get; private set;
	} = NormalizeRequiredString(handle);

	public string Email { get; private set; }  = ValidateEmail(email);
	public string? Phone { get; private set; } = NormalizeRequiredString(phone);
	public bool     EmailVerified { get; private set; } = false;
	public bool     PhoneVerified { get; private set; } = false;
	public UserRole Role { get; private set; }          = UserRole.Customer;

	private static string ValidateEmail(string email) {
		email = NormalizeRequiredString(email);
		if (email.Length < 8) {
			throw new ArgumentException(
			    "Email address must be longer than 8 characters.");
		}
		return email;
	}

	// NOTE: Don't implement this now, phone number validation should be done in
	// the application layer with Google's libphonenumber.
	// private static string ValidatePhone(string phone) {
	// 	phone = NormalizeRequiredString(phone);
	//
	// 	if (phone.StartsWith())
	//
	// 	if (phone.Length != 10) {
	// 		throw new ArgumentException(
	// 		    "Normalized phone number must be 10 characters and must start
	// with 1 (eg. 1xxxxxxxxx).");
	// 	}
	// 	return phone;
	// }

	public void
	SetEmailVerificationStatus(bool status) => EmailVerified = status;

	public void
	SetPhoneVerificationStatus(bool status) => EmailVerified = status;

	public void SetRole(UserRole role) => Role = role;

	public void UpdateInformation(string firstName, string lastName,
	                              string handle, string email, string phone) {
		FirstName = NormalizeRequiredString(firstName);
		LastName  = NormalizeRequiredString(lastName);
		Handle    = NormalizeRequiredString(handle);
		Email     = ValidateEmail(email);
		Phone     = NormalizeRequiredString(phone);
		UpdatedAt = DateTime.Now;
	}
}
