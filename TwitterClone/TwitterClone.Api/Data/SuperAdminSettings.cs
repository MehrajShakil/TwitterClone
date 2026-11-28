namespace TwitterClone.Api.Data
{
    public class SuperAdminSettings
    {
        public const string SectionName = "SuperAdmin";

        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = "superadmin";
        public string FirstName { get; set; } = "Super";
        public string LastName { get; set; } = "Admin";

        // Comes from user secrets or an environment variable, never from Git.
        public string Password { get; set; } = string.Empty;
    }
}
