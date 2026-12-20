namespace SupportTicketSystem.Domain.Entities;

public class TicketReplyStorage(Guid replyId, string url) : BaseEntity {
	public Guid   ReplyId { get; private set; } = replyId;
	public string Url { get; private set; }     = NormalizeRequiredString(url);
}
