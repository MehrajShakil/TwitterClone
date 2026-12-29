namespace TwitterClone.Application.Dtos
{
    // Returned by every like and unlike call, for tweets and comments.
    public class LikeSummaryDto
    {
        public required Guid TargetId { get; set; } // the tweet or comment id
        public int LikeCount { get; set; }
        public bool LikedByMe { get; set; }
    }
}


