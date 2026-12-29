using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("comments");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Content).IsRequired().HasMaxLength(Comment.MaxContentLength);

            // We always read "the comments of one tweet, oldest first".
            builder.HasIndex(c => new { c.TweetId, c.CreatedAt });

            builder.HasOne(c => c.Tweet).WithMany().HasForeignKey(c => c.TweetId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}


