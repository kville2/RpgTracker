namespace RpgTracker.Models
{
    public class User
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CampaignUser> CampaignUsers { get; set; } = new List<CampaignUser>();
    }
}
