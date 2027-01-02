namespace TwitterClone.Domain.Entities
{
    public sealed class LikeNotification : Notification
    {
        // EF Core uses this one when it reads a row.
        private LikeNotification() : base("Like")
        {
        }

        public LikeNotification(Guid likeByUserId) : base("Like")
        {
            TriggeredByUserId = likeByUserId;
        }

        public override string DescribeRecord()
        {
            var baseRecord = base.DescribeRecord();
            return $"{baseRecord}, TriggeredByUserId: {TriggeredByUserId}";
        }

        public override string GetMessage()
        {
            return CommentId == null ? "liked your tweet" : "liked your comment";
        }
    }
}
