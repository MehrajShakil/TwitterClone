namespace TwitterClone.Domain.Entities
{
    public class Comment : BaseEntity
    {
        // const, not static: a const can be used inside [StringLength(...)].
        public const int MaxContentLength = 200;

        public Comment(Guid tweetId, Guid userId, string content) : base(Guid.NewGuid())
        {
            TweetId = tweetId;
            UserId = userId;
            Content = content;
        }

        public Guid TweetId { get; set; }
        public Tweet Tweet { get; set; } = null!;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string Content { get; set; }
    }
}


