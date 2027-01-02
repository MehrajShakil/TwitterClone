using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("notifications");
            builder.HasKey(n => n.Id);

            // One table for every kind of notification. "Type" tells EF Core which class a row is.
            builder.Property(n => n.Type).HasMaxLength(20);
            builder.HasDiscriminator(n => n.Type)
                .HasValue<LikeNotification>("Like")
                .HasValue<CommentNotification>("Comment")
                .HasValue<MentionNotification>("Mention");

            // We always read "the notifications of one user, newest first".
            builder.HasIndex(n => new { n.UserId, n.CreatedAt });

            // A notification can't outlive its users, its tweet or its comment.
            builder.HasOne<User>().WithMany().HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(n => n.TriggeredByUser).WithMany().HasForeignKey(n => n.TriggeredByUserId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(n => n.Tweet).WithMany().HasForeignKey(n => n.TweetId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(n => n.Comment).WithMany().HasForeignKey(n => n.CommentId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
