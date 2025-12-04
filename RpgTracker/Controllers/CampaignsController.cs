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
    [Route("api/[controller]")]
    [Authorize]
    public class CampaignsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CampaignsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CampaignDto>>> GetMyCampaigns()
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var campaigns = await _db.CampaignUsers
                .Where(cu => cu.UserId == userId.Value)
                .Select(cu => cu.Campaign)
                .Distinct()
                .Select(c => new CampaignDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    SystemType = c.SystemType,
                    CreatedByUserId = c.CreatedByUserId,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return Ok(campaigns);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CampaignDto>> GetById(Guid id)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var campaign = await _db.CampaignUsers
                .Where(cu => cu.UserId == userId.Value && cu.CampaignId == id)
                .Select(cu => cu.Campaign)
                .FirstOrDefaultAsync();

            if (campaign == null)
                return NotFound();

            var dto = new CampaignDto
            {
                Id = campaign.Id,
                Name = campaign.Name,
                SystemType = campaign.SystemType,
                CreatedByUserId = campaign.CreatedByUserId,
                CreatedAt = campaign.CreatedAt
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<CampaignDto>> Create([FromBody] CampaignCreateRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var campaign = new Campaign
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                SystemType = request.SystemType,
                CreatedByUserId = userId.Value,
                CreatedAt = DateTime.UtcNow
            };

            var link = new CampaignUser
            {
                Id = Guid.NewGuid(),
                UserId = userId.Value,
                CampaignId = campaign.Id,
                Role = CampaignRole.DungeonMaster
            };

            _db.Campaigns.Add(campaign);
            _db.CampaignUsers.Add(link);
            await _db.SaveChangesAsync();

            var dto = new CampaignDto
            {
                Id = campaign.Id,
                Name = campaign.Name,
                SystemType = campaign.SystemType,
                CreatedByUserId = campaign.CreatedByUserId,
                CreatedAt = campaign.CreatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = campaign.Id }, dto);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CampaignDto>> Update(Guid id, [FromBody] CampaignUpdateRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var membership = await _db.CampaignUsers
                .Include(cu => cu.Campaign)
                .FirstOrDefaultAsync(cu => cu.CampaignId == id && cu.UserId == userId.Value);

            if (membership == null)
                return NotFound();

            if (membership.Role != CampaignRole.DungeonMaster)
                return Forbid();

            var campaign = membership.Campaign;

            campaign.Name = request.Name.Trim();
            campaign.SystemType = request.SystemType;

            await _db.SaveChangesAsync();

            var dto = new CampaignDto
            {
                Id = campaign.Id,
                Name = campaign.Name,
                SystemType = campaign.SystemType,
                CreatedByUserId = campaign.CreatedByUserId,
                CreatedAt = campaign.CreatedAt
            };

            return Ok(dto);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var membership = await _db.CampaignUsers
                .Include(cu => cu.Campaign)
                .FirstOrDefaultAsync(cu => cu.CampaignId == id && cu.UserId == userId.Value);

            if (membership == null)
                return NotFound();

            if (membership.Role != CampaignRole.DungeonMaster)
                return Forbid();

            var campaign = membership.Campaign;

            var links = _db.CampaignUsers.Where(cu => cu.CampaignId == id);

            _db.CampaignUsers.RemoveRange(links);
            _db.Campaigns.Remove(campaign);

            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
