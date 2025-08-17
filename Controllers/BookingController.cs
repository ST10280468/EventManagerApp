using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventPlanningApp.Models;
using Microsoft.Extensions.Logging;
using EventPlanningApp.Services;

namespace EventPlanningApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BookingController> _logger;

        public BookingController(ApplicationDbContext context, ILogger<BookingController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Booking/Index
        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .ToListAsync();

            return View(bookings);
        }

        // GET: Booking/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Events = await _context.Events.ToListAsync();
            ViewBag.Venues = await _context.Venues.ToListAsync();
            return View();
        }

        // POST: Booking/Create
        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                var selectedEvent = await _context.Events.FindAsync(booking.event_id);
                var selectedVenue = await _context.Venues.FindAsync(booking.id); // FIXED

                if (selectedEvent == null || selectedVenue == null)
                {
                    TempData["ErrorMessage"] = "Invalid Event or Venue selected.";
                }
                else
                {
                    booking.Event = selectedEvent;
                    booking.Venue = selectedVenue;

                    _context.Bookings.Add(booking);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Booking created successfully!";
                    return RedirectToAction("Index");
                }
            }

            ViewBag.Events = await _context.Events.ToListAsync();
            ViewBag.Venues = await _context.Venues.ToListAsync();
            return View(booking);
        }

        // GET: Booking/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                _logger.LogWarning("Booking with ID {BookingId} not found.", id);
                return NotFound();
            }

            ViewBag.Events = await _context.Events.ToListAsync();
            ViewBag.Venues = await _context.Venues.ToListAsync();
            return View(booking);
        }

        // POST: Booking/Edit/{id}
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.booking_id)
            {
                _logger.LogWarning("Booking ID mismatch: {ExpectedId} != {ProvidedId}", id, booking.booking_id);
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Entry(booking).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Booking updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating booking.");
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }

            ViewBag.Events = await _context.Events.ToListAsync();
            ViewBag.Venues = await _context.Venues.ToListAsync();
            return View(booking);
        }

        // GET: Booking/Delete/{id}
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(b => b.booking_id == id);

            if (booking == null)
            {
                _logger.LogWarning("Booking with ID {BookingId} not found for deletion.", id);
                return NotFound();
            }

            return View(booking);
        }

        // POST: Booking/Delete/{id}
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                _logger.LogWarning("Booking with ID {BookingId} not found for deletion.", id);
                return NotFound();
            }

            try
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting booking with ID {BookingId}.", id);
                ModelState.AddModelError("", $"Error: {ex.Message}");
                return RedirectToAction("Index");
            }
        }
    }
}
