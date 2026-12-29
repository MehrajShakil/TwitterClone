namespace TwitterClone.Domain.Entities
{
    public class CommentLike : BaseEntity
    {
        public CommentLike(Guid commentId, Guid userId) : base(Guid.NewGuid())
        {
            CommentId = commentId;
            UserId = userId;
        }

        public Guid CommentId { get; set; }
        public Comment Comment { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}


