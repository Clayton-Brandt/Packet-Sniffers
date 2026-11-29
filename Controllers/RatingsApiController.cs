using EarbudExplorer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Packet_Sniffers.Data;
using System.Security.Claims;

namespace Packet_Sniffers.Controllers
{
    // Handles community ratings for earbuds.
    // This is separate from Earbud.Rating, which is the admin expert rating.
    [ApiController]
    [Route("api/earbuds/{earbudId:int}/ratings")]
    public class RatingsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public RatingsApiController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // The current logged-in user's ID (null if not logged in).
        private string? CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        // GET: /api/earbuds/1/ratings
        // Public. Returns { average, count, myRating }.
        // myRating is null if not logged in or has not rated.
        [HttpGet]
        public async Task<IActionResult> GetSummary(int earbudId)
        {
            bool earbudExists = await _context.Earbuds
                .AnyAsync(e => e.EarbudId == earbudId);

            if (!earbudExists)
            {
                return NotFound();
            }

            var values = await _context.Ratings
                .Where(r => r.EarbudId == earbudId)
                .Select(r => r.Value)
                .ToListAsync();

            string? userId = CurrentUserId;

            int? myRating = null;
            if (userId != null)
            {
                myRating = await _context.Ratings
                    .Where(r => r.EarbudId == earbudId && r.UserId == userId)
                    .Select(r => (int?)r.Value)
                    .FirstOrDefaultAsync();
            }

            double average = values.Count == 0
                ? 0
                : Math.Round(values.Average(), 2);

            return Ok(new
            {
                EarbudId = earbudId,
                Average = average,
                Count = values.Count,
                MyRating = myRating
            });
        }

        // POST: /api/earbuds/1/ratings
        // Requires login. Upserts the user's rating for this earbud.
        // Re-rating just updates the existing row.
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Submit(int earbudId, [FromBody] RatingRequest request)
        {
            string? userId = CurrentUserId;
            if (userId == null)
            {
                return Unauthorized();
            }

            bool earbudExists = await _context.Earbuds
                .AnyAsync(e => e.EarbudId == earbudId);

            if (!earbudExists)
            {
                return NotFound();
            }

            Rating? existing = await _context.Ratings
                .FirstOrDefaultAsync(r =>
                    r.EarbudId == earbudId && r.UserId == userId);

            if (existing == null)
            {
                _context.Ratings.Add(new Rating
                {
                    EarbudId = earbudId,
                    UserId = userId,
                    Value = request.Value,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else
            {
                existing.Value = request.Value;
                existing.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            // Return the fresh summary so the frontend can update in one round trip.
            return await GetSummary(earbudId);
        }

        // DELETE: /api/earbuds/1/ratings
        // Requires login. Removes the current user's rating for this earbud.
        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> Delete(int earbudId)
        {
            string? userId = CurrentUserId;
            if (userId == null)
            {
                return Unauthorized();
            }

            Rating? rating = await _context.Ratings
                .FirstOrDefaultAsync(r =>
                    r.EarbudId == earbudId && r.UserId == userId);

            if (rating == null)
            {
                return NotFound();
            }

            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();

            return await GetSummary(earbudId);
        }
    }
}