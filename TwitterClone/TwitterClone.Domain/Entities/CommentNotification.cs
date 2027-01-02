namespace TwitterClone.Domain.Entities
{
    public sealed class CommentNotification : Notification
    {
        // EF Core uses this one when it reads a row.
        private CommentNotification() : base("Comment")
        {
        }

        public CommentNotification(Guid commentByUserId) : base("Comment")
        {
            TriggeredByUserId = commentByUserId;
        }

        public override string DescribeRecord()
        {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, TriggeredByUserId: {TriggeredByUserId}";
        }

        public override string GetMessage()
        {
            return "commented on your tweet";
        }
    }
}
