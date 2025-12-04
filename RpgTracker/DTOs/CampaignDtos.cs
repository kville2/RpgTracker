using RpgTracker.Models;

namespace RpgTracker.Dtos
{
    public class CampaignCreateRequest
    {
        public string Name { get; set; } = default!;
        public SystemType SystemType { get; set; } = SystemType.Hp5e;
    }

    public class CampaignUpdateRequest
    {
        public string Name { get; set; } = default!;
        public SystemType SystemType { get; set; } = SystemType.Hp5e;
    }

    public class CampaignDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public SystemType SystemType { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
