namespace CleanApp.Infrastructure
{
    public sealed class SeedDataOptions
    {
        public bool Enabled { get; set; } = true;
        public string RoleName { get; set; } = "Admin";
        public string AdminEmail { get; set; } = "admin@clean.app";
        public string AdminPassword { get; set; } = "place_your_password_here";
    }
}
