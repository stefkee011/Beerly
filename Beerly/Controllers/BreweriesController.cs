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
    public class BreweriesController : ControllerBase
    {
        private const int NewPerDay = 3;

        private readonly BeerlyContext _context;
        private readonly BlockedWords _blocked;

        public BreweriesController(BeerlyContext context, BlockedWords blocked)
        {
            _context = context;
            _blocked = blocked;
        }

        private static object Dto(Brewery b) =>
            new { b.Id, b.Name, b.Country, verified = b.Status == ModerationStatus.Verified };

        
        [HttpGet]
        public async Task<ActionResult> Search(string? search, string? country, int limit = 10)
        {
            limit = Math.Clamp(limit, 1, 25);

            var query = _context.Breweries
                .AsNoTracking()
                .Where(b => b.Status != ModerationStatus.Hidden);

            if (!string.IsNullOrWhiteSpace(country))
            {
                var code = country.Trim().ToUpperInvariant();
                query = query.Where(b => b.Country == code);
            }

            var term = NameNormalizer.Normalize(search ?? string.Empty);
            if (term.Length > 0)
            {
                query = query.Where(b => b.NormalizedName.Contains(term));
            }

            var items = await query
                .OrderBy(b => b.Status == ModerationStatus.Verified ? 0 : 1)
                .ThenBy(b => b.Name)
                .Take(limit)
                .ToListAsync();

            return Ok(items.Select(Dto));
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> Create(CreateBreweryRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            
            if (!await _context.Users.AnyAsync(u => u.Id == userId && !u.IsDeleted))
            {
                return Unauthorized();
            }

            var name = NameRules.Clean(request.Name);
            var problem = NameRules.Check(name, 2, 100, _blocked);
            if (problem is not null) return BadRequest(new { code = problem });

            var normalized = NameNormalizer.Normalize(name);
            if (normalized.Length < 2) return BadRequest(new { code = "too_short" });
            if (normalized.Length > 150) return BadRequest(new { code = "too_long" });

            var country = request.Country.ToUpperInvariant();
            var sameCountry = await _context.Breweries.Where(b => b.Country == country).ToListAsync();

            
            var exact = sameCountry.FirstOrDefault(b => b.NormalizedName == normalized);
            if (exact is not null)
            {
                return exact.Status == ModerationStatus.Hidden
                    ? BadRequest(new { code = "not_allowed" })
                    : Ok(new { brewery = Dto(exact), existing = true });
            }

            if (!request.ConfirmNew)
            {
                var similar = sameCountry
                    .Where(b => b.Status != ModerationStatus.Hidden
                                && Similarity.IsNearDuplicate(normalized, b.NormalizedName))
                    .Take(3)
                    .Select(Dto)
                    .ToList();

                if (similar.Count > 0)
                {
                    return Conflict(new { code = "similar_exists", suggestions = similar });
                }
            }

            var since = DateTime.UtcNow.AddHours(-24);
            var recent = await _context.Breweries
                .CountAsync(b => b.CreatedByUserId == userId && b.CreatedAt > since);

            if (recent >= NewPerDay)
            {
                return StatusCode(StatusCodes.Status429TooManyRequests, new { code = "rate_limited" });
            }

            var brewery = new Brewery
            {
                Name = name,
                NormalizedName = normalized,
                Country = country,
                Status = ModerationStatus.Unverified,
                Source = "user",
                CreatedByUserId = userId
            };

            _context.Breweries.Add(brewery);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                
                return Conflict(new { code = "already_exists" });
            }

            return StatusCode(StatusCodes.Status201Created, new { brewery = Dto(brewery), existing = false });
        }
    }
}