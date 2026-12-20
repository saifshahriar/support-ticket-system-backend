namespace SupportTicketSystem.Domain.Entities;

public class TicketReplyStorage(Guid replyId, string url) : Media
(url) {
	public Guid ReplyId { get; private set; } = replyId;
}
