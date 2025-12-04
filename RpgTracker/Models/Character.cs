namespace RpgTracker.Models
{
    public class Character
    {
        public Guid Id { get; set; }

        public Guid CampaignId { get; set; }
        public Guid OwnerUserId { get; set; }

        public string Name { get; set; } = default!;
        public string Class { get; set; } = default!;
        public int Level { get; set; } = 1;

        public string? House { get; set; }
        public int Experience { get; set; } = 0;
        public decimal Gold { get; set; } = 0m;

        public string? ExternalSheetUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Campaign Campaign { get; set; } = default!;
        public User OwnerUser { get; set; } = default!;

        public ICollection<DowntimeActivity> DowntimeActivities { get; set; } = new List<DowntimeActivity>();
    }
}
