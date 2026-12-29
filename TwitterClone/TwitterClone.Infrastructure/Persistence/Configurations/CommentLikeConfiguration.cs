using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.Configurations
{
    public class CommentLikeConfiguration : IEntityTypeConfiguration<CommentLike>
    {
        public void Configure(EntityTypeBuilder<CommentLike> builder)
        {
            builder.ToTable("comment_likes");
            builder.HasKey(cl => cl.Id);

            builder.HasIndex(cl => new { cl.CommentId, cl.UserId }).IsUnique();

            builder.HasOne(c => c.Comment).WithMany().HasForeignKey(cl => cl.CommentId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(c => c.User).WithMany().HasForeignKey(cl => cl.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}


