namespace RpgTracker.Models
{
    public enum DowntimeStatus
    {
        Planned = 0,
        Completed = 1,
        Cancelled = 2
    }

    public class DowntimeActivity
    {
        public Guid Id { get; set; }

        public Guid CharacterId { get; set; }
        public Guid DowntimePeriodId { get; set; }
        public Guid DowntimeActivityTypeId { get; set; }

        public int DurationHours { get; set; }

        public DowntimeStatus Status { get; set; } = DowntimeStatus.Planned;

        // Simple outcome fields for now; can expand later
        public int? RollResult { get; set; }
        public string? OutcomeSummary { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Character Character { get; set; } = default!;
        public DowntimePeriod DowntimePeriod { get; set; } = default!;
        public DowntimeActivityType DowntimeActivityType { get; set; } = default!;
    }
}
