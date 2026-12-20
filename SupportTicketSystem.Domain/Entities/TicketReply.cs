namespace SupportTicketSystem.Domain.Entities;

public class TicketReply(Guid ticketId, Guid repliedBy, string replyText) :
    BaseEntity {
	public Guid   TicketId { get; private set; }  = ticketId;
	public Guid   RepliedBy { get; private set; } = repliedBy;
	public string ReplyText {
		get; private set;
	} = NormalizeRequiredString(replyText);

	public void UpdateReply(string replyText) {
		ReplyText = NormalizeRequiredString(replyText);
		UpdatedAt = DateTime.UtcNow;
	}
}
