using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RpgTracker.Data;
using RpgTracker.Dtos;
using RpgTracker.Infrastructure;
using RpgTracker.Models;

namespace RpgTracker.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class DowntimeController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public DowntimeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // PERIODS ---------------------------------------------------------

        // GET /api/campaigns/{campaignId}/downtime-periods
        [HttpGet("campaigns/{campaignId:guid}/downtime-periods")]
        public async Task<ActionResult<IEnumerable<DowntimePeriodDto>>> GetPeriods(Guid campaignId)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var isMember = await _db.CampaignUsers
                .AnyAsync(cu => cu.CampaignId == campaignId && cu.UserId == userId.Value);

            if (!isMember)
                return Forbid();

            var periods = await _db.DowntimePeriods
                .Where(p => p.CampaignId == campaignId)
                .OrderBy(p => p.StartDate)
                .Select(p => new DowntimePeriodDto
                {
                    Id = p.Id,
                    CampaignId = p.CampaignId,
                    Name = p.Name,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    BaseHoursPerCharacter = p.BaseHoursPerCharacter
                })
                .ToListAsync();

            return Ok(periods);
        }

        // POST /api/campaigns/{campaignId}/downtime-periods  (DM only)
        [HttpPost("campaigns/{campaignId:guid}/downtime-periods")]
        public async Task<ActionResult<DowntimePeriodDto>> CreatePeriod(Guid campaignId, [FromBody] DowntimePeriodCreateRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var membership = await _db.CampaignUsers
                .FirstOrDefaultAsync(cu => cu.CampaignId == campaignId && cu.UserId == userId.Value);

            if (membership == null)
                return Forbid();

            if (membership.Role != CampaignRole.DungeonMaster)
                return Forbid();

            var period = new DowntimePeriod
            {
                Id = Guid.NewGuid(),
                CampaignId = campaignId,
                Name = request.Name.Trim(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                BaseHoursPerCharacter = request.BaseHoursPerCharacter
            };

            _db.DowntimePeriods.Add(period);
            await _db.SaveChangesAsync();

            var dto = new DowntimePeriodDto
            {
                Id = period.Id,
                CampaignId = period.CampaignId,
                Name = period.Name,
                StartDate = period.StartDate,
                EndDate = period.EndDate,
                BaseHoursPerCharacter = period.BaseHoursPerCharacter
            };

            return CreatedAtAction(nameof(GetPeriods), new { campaignId }, dto);
        }

        // ACTIVITY TYPES --------------------------------------------------

        // GET /api/campaigns/{campaignId}/downtime-activity-types
        [HttpGet("campaigns/{campaignId:guid}/downtime-activity-types")]
        public async Task<ActionResult<IEnumerable<DowntimeActivityTypeDto>>> GetActivityTypes(Guid campaignId)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var isMember = await _db.CampaignUsers
                .AnyAsync(cu => cu.CampaignId == campaignId && cu.UserId == userId.Value);

            if (!isMember)
                return Forbid();

            var types = await _db.DowntimeActivityTypes
                .Where(t => t.CampaignId == campaignId)
                .Select(t => new DowntimeActivityTypeDto
                {
                    Id = t.Id,
                    CampaignId = t.CampaignId,
                    Name = t.Name,
                    Category = t.Category,
                    RulesJson = t.RulesJson
                })
                .ToListAsync();

            return Ok(types);
        }

        // POST /api/campaigns/{campaignId}/downtime-activity-types (DM only)
        [HttpPost("campaigns/{campaignId:guid}/downtime-activity-types")]
        public async Task<ActionResult<DowntimeActivityTypeDto>> CreateActivityType(
            Guid campaignId,
            [FromBody] DowntimeActivityTypeCreateRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var membership = await _db.CampaignUsers
                .FirstOrDefaultAsync(cu => cu.CampaignId == campaignId && cu.UserId == userId.Value);

            if (membership == null)
                return Forbid();

            if (membership.Role != CampaignRole.DungeonMaster)
                return Forbid();

            var type = new DowntimeActivityType
            {
                Id = Guid.NewGuid(),
                CampaignId = campaignId,
                Name = request.Name.Trim(),
                Category = request.Category.Trim(),
                RulesJson = request.RulesJson
            };

            _db.DowntimeActivityTypes.Add(type);
            await _db.SaveChangesAsync();

            var dto = new DowntimeActivityTypeDto
            {
                Id = type.Id,
                CampaignId = type.CampaignId,
                Name = type.Name,
                Category = type.Category,
                RulesJson = type.RulesJson
            };

            return CreatedAtAction(nameof(GetActivityTypes), new { campaignId }, dto);
        }

        // ACTIVITIES ------------------------------------------------------

        // GET /api/characters/{characterId}/downtime-activities?periodId=...
        [HttpGet("characters/{characterId:guid}/downtime-activities")]
        public async Task<ActionResult<IEnumerable<DowntimeActivityDto>>> GetActivities(
            Guid characterId,
            [FromQuery] Guid? periodId)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var character = await _db.Characters.FirstOrDefaultAsync(c => c.Id == characterId);
            if (character == null)
                return NotFound();

            var membership = await _db.CampaignUsers
                .FirstOrDefaultAsync(cu => cu.CampaignId == character.CampaignId && cu.UserId == userId.Value);

            if (membership == null)
                return Forbid();

            var query = _db.DowntimeActivities.Where(a => a.CharacterId == characterId);

            if (periodId.HasValue)
                query = query.Where(a => a.DowntimePeriodId == periodId.Value);

            var list = await query
                .OrderBy(a => a.CreatedAt)
                .Select(a => new DowntimeActivityDto
                {
                    Id = a.Id,
                    CharacterId = a.CharacterId,
                    DowntimePeriodId = a.DowntimePeriodId,
                    DowntimeActivityTypeId = a.DowntimeActivityTypeId,
                    DurationHours = a.DurationHours,
                    Status = a.Status,
                    RollResult = a.RollResult,
                    OutcomeSummary = a.OutcomeSummary,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST /api/characters/{characterId}/downtime-activities
        [HttpPost("characters/{characterId:guid}/downtime-activities")]
        public async Task<ActionResult<DowntimeActivityDto>> CreateActivity(
            Guid characterId,
            [FromBody] DowntimeActivityCreateRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var character = await _db.Characters.FirstOrDefaultAsync(c => c.Id == characterId);
            if (character == null)
                return NotFound();

            var membership = await _db.CampaignUsers
                .FirstOrDefaultAsync(cu => cu.CampaignId == character.CampaignId && cu.UserId == userId.Value);

            if (membership == null)
                return Forbid();

            // Owner or DM can add downtime activities
            if (character.OwnerUserId != userId.Value && membership.Role != CampaignRole.DungeonMaster)
                return Forbid();

            var period = await _db.DowntimePeriods
                .FirstOrDefaultAsync(p => p.Id == request.DowntimePeriodId && p.CampaignId == character.CampaignId);
            if (period == null)
                return BadRequest("Invalid downtime period.");

            var type = await _db.DowntimeActivityTypes
                .FirstOrDefaultAsync(t => t.Id == request.DowntimeActivityTypeId && t.CampaignId == character.CampaignId);
            if (type == null)
                return BadRequest("Invalid downtime activity type.");

            var activity = new DowntimeActivity
            {
                Id = Guid.NewGuid(),
                CharacterId = characterId,
                DowntimePeriodId = request.DowntimePeriodId,
                DowntimeActivityTypeId = request.DowntimeActivityTypeId,
                DurationHours = request.DurationHours,
                Status = DowntimeStatus.Planned
            };

            _db.DowntimeActivities.Add(activity);
            await _db.SaveChangesAsync();

            var dto = new DowntimeActivityDto
            {
                Id = activity.Id,
                CharacterId = activity.CharacterId,
                DowntimePeriodId = activity.DowntimePeriodId,
                DowntimeActivityTypeId = activity.DowntimeActivityTypeId,
                DurationHours = activity.DurationHours,
                Status = activity.Status,
                RollResult = activity.RollResult,
                OutcomeSummary = activity.OutcomeSummary,
                CreatedAt = activity.CreatedAt
            };

            return CreatedAtAction(nameof(GetActivities), new { characterId }, dto);
        }

        // POST /api/characters/{characterId}/downtime-activities/{activityId}/complete
        [HttpPost("characters/{characterId:guid}/downtime-activities/{activityId:guid}/complete")]
        public async Task<ActionResult<DowntimeActivityDto>> CompleteActivity(
            Guid characterId,
            Guid activityId,
            [FromBody] DowntimeActivityCompleteRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var character = await _db.Characters.FirstOrDefaultAsync(c => c.Id == characterId);
            if (character == null)
                return NotFound();

            var membership = await _db.CampaignUsers
                .FirstOrDefaultAsync(cu => cu.CampaignId == character.CampaignId && cu.UserId == userId.Value);

            if (membership == null)
                return Forbid();

            if (character.OwnerUserId != userId.Value && membership.Role != CampaignRole.DungeonMaster)
                return Forbid();

            var activity = await _db.DowntimeActivities
                .FirstOrDefaultAsync(a => a.Id == activityId && a.CharacterId == characterId);
            if (activity == null)
                return NotFound();

            activity.Status = DowntimeStatus.Completed;
            activity.RollResult = request.RollResult;
            activity.OutcomeSummary = request.OutcomeSummary;

            await _db.SaveChangesAsync();

            var dto = new DowntimeActivityDto
            {
                Id = activity.Id,
                CharacterId = activity.CharacterId,
                DowntimePeriodId = activity.DowntimePeriodId,
                DowntimeActivityTypeId = activity.DowntimeActivityTypeId,
                DurationHours = activity.DurationHours,
                Status = activity.Status,
                RollResult = activity.RollResult,
                OutcomeSummary = activity.OutcomeSummary,
                CreatedAt = activity.CreatedAt
            };

            return Ok(dto);
        }
    }
}
