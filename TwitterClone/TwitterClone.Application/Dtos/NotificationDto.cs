namespace TwitterClone.Application.Dtos
{
    public class NotificationDto
    {
        public required Guid Id { get; set; }
        public required string Type { get; set; }
        public required string Message { get; set; } // "liked your tweet"
        public required string ActorName { get; set; }
        public required string ActorUsername { get; set; }
        public string? ActorAvatarUrl { get; set; }
        public Guid? TweetId { get; set; }
        public Guid? CommentId { get; set; }
        public string? Preview { get; set; } // the text of the comment or the tweet
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
