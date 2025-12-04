namespace RpgTracker.Models
{
    public class DowntimePeriod
    {
        public Guid Id { get; set; }

        public Guid CampaignId { get; set; }

        public string Name { get; set; } = default!;  // e.g. "Between Session 3 and 4"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Base downtime hours per character this period
        public int BaseHoursPerCharacter { get; set; } = 40;

        public Campaign Campaign { get; set; } = default!;
        public ICollection<DowntimeActivity> Activities { get; set; } = new List<DowntimeActivity>();
    }
}
