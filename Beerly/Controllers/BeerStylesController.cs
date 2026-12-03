using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beerly.Data;
using Beerly.Models;
using Beerly.Services;

namespace Beerly.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BeerStylesController : ControllerBase
    {
        private const int NewPerDay = 3;

        private readonly BeerlyContext _context;
        private readonly BlockedWords _blocked;

        public BeerStylesController(BeerlyContext context, BlockedWords blocked)
        {
            _context = context;
            _blocked = blocked;
        }

        private static object Dto(BeerStyle s) =>
            new { s.Id, s.Name, s.Family, verified = s.Status == ModerationStatus.Verified };

        
        [HttpGet]
        public async Task<ActionResult> List(string? search)
        {
            var query = _context.BeerStyles
                .AsNoTracking()
                .Where(s => s.Status != ModerationStatus.Hidden);

            var term = NameNormalizer.Normalize(search ?? string.Empty);
            if (term.Length > 0)
            {
                query = query.Where(s => s.NormalizedName.Contains(term));
            }

            var items = await query
                .OrderBy(s => s.Status == ModerationStatus.Verified ? 0 : 1)
                .ThenBy(s => s.Family)
                .ThenBy(s => s.Name)
                .Take(100)
                .ToListAsync();

            return Ok(items.Select(Dto));
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> Create(CreateStyleRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            if (!await _context.Users.AnyAsync(u => u.Id == userId && !u.IsDeleted))
            {
                return Unauthorized();
            }

            var name = NameRules.Clean(request.Name);
            var problem = NameRules.Check(name, 3, 60, _blocked);
            if (problem is not null) return BadRequest(new { code = problem });

            var normalized = NameNormalizer.Normalize(name);
            if (normalized.Length < 3) return BadRequest(new { code = "too_short" });
            if (normalized.Length > 100) return BadRequest(new { code = "too_long" });

            var all = await _context.BeerStyles.ToListAsync();

            
            var exact = all.FirstOrDefault(s => s.NormalizedName == normalized);
            if (exact is not null)
            {
                return exact.Status == ModerationStatus.Hidden
                    ? BadRequest(new { code = "not_allowed" })
                    : Ok(new { style = Dto(exact), existing = true });
            }

            if (!request.ConfirmNew)
            {
                var similar = all
                    .Where(s => s.Status != ModerationStatus.Hidden
                                && Similarity.IsNearDuplicate(normalized, s.NormalizedName))
                    .Take(3)
                    .Select(Dto)
                    .ToList();

                if (similar.Count > 0)
                {
                    return Conflict(new { code = "similar_exists", suggestions = similar });
                }
            }

            var since = DateTime.UtcNow.AddHours(-24);
            var recent = await _context.BeerStyles
                .CountAsync(s => s.CreatedByUserId == userId && s.CreatedAt > since);

            if (recent >= NewPerDay)
            {
                return StatusCode(StatusCodes.Status429TooManyRequests, new { code = "rate_limited" });
            }

            var style = new BeerStyle
            {
                Name = name,
                NormalizedName = normalized,
                Family = "Other",
                Status = ModerationStatus.Unverified,
                CreatedByUserId = userId
            };

            _context.BeerStyles.Add(style);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { code = "already_exists" });
            }

            return StatusCode(StatusCodes.Status201Created, new { style = Dto(style), existing = false });
        }
    }
}