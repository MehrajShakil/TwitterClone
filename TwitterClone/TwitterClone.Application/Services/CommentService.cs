using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly ITweetRepository _tweetRepository;
        private readonly IUserRepository _userRepository;
        private readonly INotificationService _notificationService;

        public CommentService(
            ICommentRepository commentRepository,
            ITweetRepository tweetRepository,
            IUserRepository userRepository,
            INotificationService notificationService)
        {
            _commentRepository = commentRepository;
            _tweetRepository = tweetRepository;
            _userRepository = userRepository;
            _notificationService = notificationService;
        }

        public List<CommentDto>? GetComments(Guid currentUserId, Guid tweetId)
        {
            if (_tweetRepository.GetTweetById(tweetId) == null)
            {
                return null;
            }

            var comments = _commentRepository.GetCommentsByTweetId(tweetId);
            var ids = comments.Select(c => c.Id).ToList();
            var likeCounts = _commentRepository.CountCommentLikes(ids);
            var likedIds = _commentRepository.GetLikedCommentIds(currentUserId, ids);

            return comments.Select(c =>
            {
                var dto = c.ToDto();
                dto.LikeCount = likeCounts.GetValueOrDefault(c.Id);
                dto.LikedByMe = likedIds.Contains(c.Id);
                return dto;
            }).ToList();
        }

        public CommentDto? CreateComment(Guid userId, Guid tweetId, CreateCommentDto createCommentDto)
        {
            var user = _userRepository.GetUserById(userId);
            var tweet = _tweetRepository.GetTweetById(tweetId);

            if (user == null || tweet == null)
            {
                return null;
            }

            var comment = _commentRepository.AddComment(
                new Comment(tweet.Id, user.Id, createCommentDto.Content.Trim()));

            _notificationService.NotifyComment(comment, tweet.UserId);

            // Read it back so comment.User is loaded for the author fields.
            return _commentRepository.GetCommentById(comment.Id)!.ToDto();
        }

        public DeleteCommentResult DeleteComment(Guid userId, Guid commentId)
        {
            var comment = _commentRepository.GetCommentById(commentId);

            if (comment == null)
            {
                return DeleteCommentResult.NotFound;
            }

            var tweet = _tweetRepository.GetTweetById(comment.TweetId);
            var isCommentAuthor = comment.UserId == userId;
            var isTweetAuthor = tweet != null && tweet.UserId == userId;

            if (!isCommentAuthor && !isTweetAuthor)
            {
                return DeleteCommentResult.Forbidden;
            }

            _commentRepository.DeleteComment(comment);
            return DeleteCommentResult.Deleted;
        }

        public LikeSummaryDto? LikeComment(Guid userId, Guid commentId)
        {
            var comment = _commentRepository.GetCommentById(commentId);

            if (comment == null || _userRepository.GetUserById(userId) == null)
            {
                return null;
            }

            if (_commentRepository.GetCommentLike(commentId, userId) == null &&
                _commentRepository.AddCommentLike(new CommentLike(commentId, userId)))
            {
                _notificationService.NotifyLike(userId, comment.UserId, comment.TweetId, commentId);
            }

            return Summary(userId, commentId);
        }

        public LikeSummaryDto? UnlikeComment(Guid userId, Guid commentId)
        {
            var comment = _commentRepository.GetCommentById(commentId);

            if (comment == null)
            {
                return null;
            }

            var commentLike = _commentRepository.GetCommentLike(commentId, userId);

            if (commentLike != null)
            {
                _commentRepository.DeleteCommentLike(commentLike);
                _notificationService.RemoveLike(userId, comment.TweetId, commentId);
            }

            return Summary(userId, commentId);
        }

        private LikeSummaryDto Summary(Guid userId, Guid commentId)
        {
            return new LikeSummaryDto
            {
                TargetId = commentId,
                LikeCount = _commentRepository.CountCommentLikes(commentId),
                LikedByMe = _commentRepository.GetCommentLike(commentId, userId) != null
            };
        }
    }
}


