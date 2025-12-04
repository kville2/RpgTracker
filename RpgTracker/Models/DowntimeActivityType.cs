namespace RpgTracker.Models
{
    public class DowntimeActivityType
    {
        public Guid Id { get; set; }

        public Guid CampaignId { get; set; }

        public string Name { get; set; } = default!;      // e.g. "Study", "Work in Hogsmeade"
        public string Category { get; set; } = default!;  // e.g. "Study", "Job", "Training"

        // Optional rules blob; later we can make this a structured config
        public string? RulesJson { get; set; }

        public Campaign Campaign { get; set; } = default!;
        public ICollection<DowntimeActivity> Activities { get; set; } = new List<DowntimeActivity>();
    }
}
