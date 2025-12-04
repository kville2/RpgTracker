using RpgTracker.Models;

namespace RpgTracker.Dtos
{
    public class CharacterCreateRequest
    {
        public string Name { get; set; } = default!;
        public string Class { get; set; } = default!;
        public int Level { get; set; } = 1;
        public string? House { get; set; }
        public decimal Gold { get; set; } = 0m;
        public string? ExternalSheetUrl { get; set; }
    }

    public class CharacterUpdateRequest
    {
        public string Name { get; set; } = default!;
        public string Class { get; set; } = default!;
        public int Level { get; set; }
        public string? House { get; set; }
        public decimal Gold { get; set; }
        public string? ExternalSheetUrl { get; set; }
    }

    public class CharacterDto
    {
        public Guid Id { get; set; }
        public Guid CampaignId { get; set; }
        public Guid OwnerUserId { get; set; }

        public string Name { get; set; } = default!;
        public string Class { get; set; } = default!;
        public int Level { get; set; }
        public string? House { get; set; }
        public int Experience { get; set; }
        public decimal Gold { get; set; }
        public string? ExternalSheetUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
