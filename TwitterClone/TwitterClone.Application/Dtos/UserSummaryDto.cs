namespace TwitterClone.Application.Dtos
{
    // What any signed-in user may see about another user. No email, phone or roles.
    public class UserSummaryDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Username { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
