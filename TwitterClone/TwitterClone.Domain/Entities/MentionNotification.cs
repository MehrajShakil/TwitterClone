namespace TwitterClone.Domain.Entities
{
    public sealed class MentionNotification : Notification
    {
        // EF Core uses this one when it reads a row.
        private MentionNotification() : base("Mention")
        {
        }

        public MentionNotification(Guid mentionedByUserId) : base("Mention")
        {
            TriggeredByUserId = mentionedByUserId;
        }

        public override string DescribeRecord()
        {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, TriggeredByUserId: {TriggeredByUserId}";
        }

        public override string GetMessage()
        {
            return CommentId == null ? "mentioned you in a tweet" : "mentioned you in a comment";
        }
    }
}
