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
    public class CharactersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CharactersController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /api/campaigns/{campaignId}/characters
        [HttpGet("campaigns/{campaignId:guid}/characters")]
        public async Task<ActionResult<IEnumerable<CharacterDto>>> GetByCampaign(Guid campaignId)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var isMember = await _db.CampaignUsers
                .AnyAsync(cu => cu.CampaignId == campaignId && cu.UserId == userId.Value);

            if (!isMember)
                return Forbid();

            var chars = await _db.Characters
                .Where(c => c.CampaignId == campaignId)
                .Select(c => new CharacterDto
                {
                    Id = c.Id,
                    CampaignId = c.CampaignId,
                    OwnerUserId = c.OwnerUserId,
                    Name = c.Name,
                    Class = c.Class,
                    Level = c.Level,
                    House = c.House,
                    Experience = c.Experience,
                    Gold = c.Gold,
                    ExternalSheetUrl = c.ExternalSheetUrl,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return Ok(chars);
        }

        // POST /api/campaigns/{campaignId}/characters
        [HttpPost("campaigns/{campaignId:guid}/characters")]
        public async Task<ActionResult<CharacterDto>> Create(Guid campaignId, [FromBody] CharacterCreateRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var isMember = await _db.CampaignUsers
                .AnyAsync(cu => cu.CampaignId == campaignId && cu.UserId == userId.Value);

            if (!isMember)
                return Forbid();

            var character = new Character
            {
                Id = Guid.NewGuid(),
                CampaignId = campaignId,
                OwnerUserId = userId.Value,
                Name = request.Name.Trim(),
                Class = request.Class.Trim(),
                Level = request.Level,
                House = request.House,
                Gold = request.Gold,
                ExternalSheetUrl = request.ExternalSheetUrl
            };

            _db.Characters.Add(character);
            await _db.SaveChangesAsync();

            var dto = new CharacterDto
            {
                Id = character.Id,
                CampaignId = character.CampaignId,
                OwnerUserId = character.OwnerUserId,
                Name = character.Name,
                Class = character.Class,
                Level = character.Level,
                House = character.House,
                Experience = character.Experience,
                Gold = character.Gold,
                ExternalSheetUrl = character.ExternalSheetUrl,
                CreatedAt = character.CreatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = character.Id }, dto);
        }

        // GET /api/characters/{id}
        [HttpGet("characters/{id:guid}")]
        public async Task<ActionResult<CharacterDto>> GetById(Guid id)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var character = await _db.Characters.FirstOrDefaultAsync(c => c.Id == id);
            if (character == null)
                return NotFound();

            var isMember = await _db.CampaignUsers
                .AnyAsync(cu => cu.CampaignId == character.CampaignId && cu.UserId == userId.Value);

            if (!isMember)
                return Forbid();

            var dto = new CharacterDto
            {
                Id = character.Id,
                CampaignId = character.CampaignId,
                OwnerUserId = character.OwnerUserId,
                Name = character.Name,
                Class = character.Class,
                Level = character.Level,
                House = character.House,
                Experience = character.Experience,
                Gold = character.Gold,
                ExternalSheetUrl = character.ExternalSheetUrl,
                CreatedAt = character.CreatedAt
            };

            return Ok(dto);
        }

        // PUT /api/characters/{id}
        [HttpPut("characters/{id:guid}")]
        public async Task<ActionResult<CharacterDto>> Update(Guid id, [FromBody] CharacterUpdateRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var character = await _db.Characters.FirstOrDefaultAsync(c => c.Id == id);
            if (character == null)
                return NotFound();

            var membership = await _db.CampaignUsers
                .FirstOrDefaultAsync(cu => cu.CampaignId == character.CampaignId && cu.UserId == userId.Value);

            if (membership == null)
                return Forbid();

            // Owner or DM can edit
            if (character.OwnerUserId != userId.Value && membership.Role != CampaignRole.DungeonMaster)
                return Forbid();

            character.Name = request.Name.Trim();
            character.Class = request.Class.Trim();
            character.Level = request.Level;
            character.House = request.House;
            character.Gold = request.Gold;
            character.ExternalSheetUrl = request.ExternalSheetUrl;

            await _db.SaveChangesAsync();

            var dto = new CharacterDto
            {
                Id = character.Id,
                CampaignId = character.CampaignId,
                OwnerUserId = character.OwnerUserId,
                Name = character.Name,
                Class = character.Class,
                Level = character.Level,
                House = character.House,
                Experience = character.Experience,
                Gold = character.Gold,
                ExternalSheetUrl = character.ExternalSheetUrl,
                CreatedAt = character.CreatedAt
            };

            return Ok(dto);
        }
    }
}
