namespace RpgTracker.Models
{
    public enum SystemType
    {
        Dnd5e = 0,
        Hp5e = 1
    }

    public class Campaign
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public SystemType SystemType { get; set; } = SystemType.Hp5e;

        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CampaignUser> CampaignUsers { get; set; } = new List<CampaignUser>();

        // ADD THIS
        public ICollection<Character> Characters { get; set; } = new List<Character>();
    }
}
