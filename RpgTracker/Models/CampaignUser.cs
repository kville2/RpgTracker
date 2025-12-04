namespace RpgTracker.Models
{
    public enum CampaignRole
    {
        Player = 0,
        DungeonMaster = 1
    }

    public class CampaignUser
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Guid CampaignId { get; set; }

        public CampaignRole Role { get; set; } = CampaignRole.Player;

        public User User { get; set; } = default!;
        public Campaign Campaign { get; set; } = default!;
    }
}
