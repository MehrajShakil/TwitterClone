using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Api.Extensions;

namespace TwitterClone.Api.Controllers
{
    [ApiController]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // GET /api/tweets/{tweetId}/comments
        [HttpGet("/api/tweets/{tweetId:guid}/comments")]
        [ProducesResponseType(typeof(List<CommentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetComments([FromRoute] Guid tweetId)
        {
            var comments = _commentService.GetComments(User.GetUserId(), tweetId);

            if (comments == null)
            {
                return NotFound();
            }

            return Ok(comments);
        }

        // POST /api/tweets/{tweetId}/comments
        [HttpPost("/api/tweets/{tweetId:guid}/comments")]
        [ProducesResponseType(typeof(CommentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult CreateComment([FromRoute] Guid tweetId, [FromBody] CreateCommentDto createCommentDto)
        {
            var comment = _commentService.CreateComment(User.GetUserId(), tweetId, createCommentDto);

            if (comment == null)
            {
                return NotFound();
            }

            return StatusCode(StatusCodes.Status201Created, comment);
        }

        // DELETE /api/comments/{id}
        [HttpDelete("/api/comments/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteComment([FromRoute] Guid id)
        {
            var result = _commentService.DeleteComment(User.GetUserId(), id);

            if (result == DeleteCommentResult.NotFound)
            {
                return NotFound();
            }

            if (result == DeleteCommentResult.Forbidden)
            {
                return Forbid();
            }

            return NoContent();
        }

        // POST /api/comments/{id}/like
        [HttpPost("/api/comments/{id:guid}/like")]
        [ProducesResponseType(typeof(LikeSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult LikeComment([FromRoute] Guid id)
        {
            var summary = _commentService.LikeComment(User.GetUserId(), id);

            if (summary == null)
            {
                return NotFound();
            }

            return Ok(summary);
        }

        // DELETE /api/comments/{id}/like
        [HttpDelete("/api/comments/{id:guid}/like")]
        [ProducesResponseType(typeof(LikeSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UnlikeComment([FromRoute] Guid id)
        {
            var summary = _commentService.UnlikeComment(User.GetUserId(), id);

            if (summary == null)
            {
                return NotFound();
            }

            return Ok(summary);
        }
    }
}


