using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventPlanningApp.Models;
using EventPlanningApp.Services;

namespace EventPlanningApp.Controllers
{
    public class VenueController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VenueController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Venue
        public async Task<IActionResult> Index()
        {
            var venues = await _context.Venues
                .ToListAsync();  // Fetches the venue objects directly

            return View(venues);  // Passes the list of venues to the view
        }

        // GET: Venue/Create
        public IActionResult Create()
        {
            var venue = new Venue
            {
                ImageUrl = string.Empty // Initialize ImageUrl to prevent null reference
            };
            return View(venue);
        }

        // POST: Venue/Create
        [HttpPost]
        public async Task<IActionResult> Create(Venue venue, string imageUrl)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    // Store the provided image URL in the database
                    venue.ImageUrl = imageUrl;
                }

                _context.Add(venue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        // GET: Venue/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // POST: Venue/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Venue venue, string imageUrl)
        {
            // Check if the venue ID matches the one from the URL
            if (id != venue.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // If the user provided a new image URL, update it
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        venue.ImageUrl = imageUrl;
                    }

                    // Update the venue in the database
                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                // Redirect back to the index (or another page) after saving
                return RedirectToAction(nameof(Index));
            }

            // Return the view with the model if there were validation errors
            return View(venue);
        }

        // GET: Venue/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.Id == id);
            if (venue == null)
            {
                return NotFound();
            }

            return View(venue);
        }

        // POST: Venue/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues.FindAsync(id);
            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.Id == id);
        }
    }
}
