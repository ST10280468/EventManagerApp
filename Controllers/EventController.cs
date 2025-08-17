using EventPlanningApp.Models;
using EventPlanningApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;  // Import the Logger
using System.Linq;

namespace EventPlanningApp.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly ILogger<EventController> logger; // Inject logger

        public EventController(ApplicationDbContext context, ILogger<EventController> logger)
        {
            this.context = context;
            this.logger = logger;  // Assign logger
        }

        // GET: Event/Index
        public IActionResult Index()
        {
            var events = context.Events.ToList();
            return View(events);
        }

        // GET: Event/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Event/Create
        [HttpPost]
        public IActionResult Create(Event eventModel)
        {
            if (ModelState.IsValid)
            {
                context.Events.Add(eventModel);
                context.SaveChanges();
                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction("Index");
            }

            return View(eventModel);
        }

        // GET: Event/Edit/{id}
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var eventModel = context.Events.FirstOrDefault(e => e.event_id == id);

            if (eventModel == null)
            {
                return NotFound();
            }

            return View(eventModel);
        }

        // POST: Event/Edit
        [HttpPost]
        public IActionResult Edit(Event eventModel) // 🔹 No need to pass `id` separately
        {
            if (ModelState.IsValid)
            {
                var eventToUpdate = context.Events.FirstOrDefault(e => e.event_id == eventModel.event_id);

                if (eventToUpdate == null)
                {
                    return NotFound();
                }

                // Update properties
                eventToUpdate.event_name = eventModel.event_name;
                eventToUpdate.event_date = eventModel.event_date;
                eventToUpdate.event_description = eventModel.event_description;

                // Track changes and save
                context.Update(eventToUpdate);
                context.SaveChanges();

                TempData["SuccessMessage"] = "Event updated successfully!";
                return RedirectToAction("Index");
            }

            return View(eventModel);
        }

        // GET: Event/Delete/{id}
    
        public IActionResult Delete(int id)
        {
            var eventModel = context.Events.FirstOrDefault(e => e.event_id == id);

            if (eventModel == null)
            {
                return NotFound();
            }

            // Check if this event is associated with any bookings
            var bookings = context.Bookings
                .Where(b => b.event_id == id)
                .ToList();

            if (bookings.Any())
            {
                // Pass the bookings associated with the event to the view
                ViewBag.Bookings = bookings;
                ViewBag.Event = eventModel;
            }

            return View(eventModel);
        }


        // POST: Event/Delete/{id}
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var eventModel = context.Events.FirstOrDefault(e => e.event_id == id);

            if (eventModel != null)
            {
                // Check for associated bookings before deletion
                var bookings = context.Bookings
                    .Where(b => b.event_id == id)
                    .ToList();

                if (bookings.Any())
                {
                    // Log and notify user that the event is tied to bookings
                    logger.LogWarning("Event '{EventName}' (ID: {EventId}) is associated with bookings. Deleting the event will affect these bookings.",
                        eventModel.event_name, eventModel.event_id);
                    TempData["WarningMessage"] = "This event is associated with bookings. Deleting it may affect those bookings.";
                }

                // Proceed to remove the event from the database
                context.Events.Remove(eventModel);
                context.SaveChanges();

                TempData["SuccessMessage"] = "Event deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Event not found!";
            }

            return RedirectToAction("Index");
        }

    }
}
