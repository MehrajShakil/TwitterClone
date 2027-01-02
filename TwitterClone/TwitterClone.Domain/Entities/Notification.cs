namespace TwitterClone.Domain.Entities
{
    public abstract class Notification : BaseEntity
    {
        private Guid _userId;
        private string _type;
        private string _message;
        private bool _isRead;
        

        public Notification(string notificationType) : base(Guid.NewGuid())
        {
            _type = notificationType;
        }
       

        public Guid UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        // The user who caused it. Null for system notifications.
        public Guid? TriggeredByUserId { get; set; }
        public User? TriggeredByUser { get; set; }

        // What it is about. A comment notification has both: the comment and its tweet.
        public Guid? TweetId { get; set; }
        public Tweet? Tweet { get; set; }
        public Guid? CommentId { get; set; }
        public Comment? Comment { get; set; }

        public string Type
        {
            get { return _type; }
            set { _type = value; }
        }

        protected string Message
        {
            get { return _message; }
            set { _message = value; }
        }

        public bool IsRead
        {
            get { return _isRead; }
            set { _isRead = value; }
        }

        public string GetNotificationInfo()
        {
            return $"UserId: {_userId}, NotificationType: {_type}";
        }

        // Reads on from the name of the user who caused it: "Ana Rahman" + "liked your tweet".
        public abstract string GetMessage();
    }
}
