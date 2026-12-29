using System.ComponentModel.DataAnnotations;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Dtos
{
    public class CreateCommentDto
    {
        [Required(ErrorMessage = "Write something first.")]
        [StringLength(Comment.MaxContentLength, ErrorMessage = "A comment can be at most 200 characters.")]
        public required string Content { get; set; }
    }
}


