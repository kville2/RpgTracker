using RpgTracker.Models;

namespace RpgTracker.Dtos
{
    public class DowntimePeriodCreateRequest
    {
        public string Name { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int BaseHoursPerCharacter { get; set; } = 40;
    }

    public class DowntimePeriodDto
    {
        public Guid Id { get; set; }
        public Guid CampaignId { get; set; }
        public string Name { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int BaseHoursPerCharacter { get; set; }
    }

    public class DowntimeActivityTypeCreateRequest
    {
        public string Name { get; set; } = default!;
        public string Category { get; set; } = default!;
        public string? RulesJson { get; set; }
    }

    public class DowntimeActivityTypeDto
    {
        public Guid Id { get; set; }
        public Guid CampaignId { get; set; }
        public string Name { get; set; } = default!;
        public string Category { get; set; } = default!;
        public string? RulesJson { get; set; }
    }

    public class DowntimeActivityCreateRequest
    {
        public Guid DowntimePeriodId { get; set; }
        public Guid DowntimeActivityTypeId { get; set; }
        public int DurationHours { get; set; }
    }

    public class DowntimeActivityCompleteRequest
    {
        public int? RollResult { get; set; }
        public string? OutcomeSummary { get; set; }
    }

    public class DowntimeActivityDto
    {
        public Guid Id { get; set; }
        public Guid CharacterId { get; set; }
        public Guid DowntimePeriodId { get; set; }
        public Guid DowntimeActivityTypeId { get; set; }

        public int DurationHours { get; set; }
        public DowntimeStatus Status { get; set; }
        public int? RollResult { get; set; }
        public string? OutcomeSummary { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
