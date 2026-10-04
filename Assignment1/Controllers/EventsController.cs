using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment1.Controllers
{
    public class EventsController : Controller
    {
        private static readonly List<Event> Events = new()
        {
            new Event
            {
                Id = 1,
                Title = "Campus Career Fair",
                Date = new DateTime(2026, 02, 01),
                Location = "Gym",
                Attendees = new()
            },
            new Event
            {
                Id = 2,
                Title = "Tech Talk",
                Date = new DateTime(2026, 02, 08),
                Location = "Auditorium",
                Attendees = new()
            },
            new Event
            {
                Id = 3,
                Title = "Hack Night",
                Date = new DateTime(2026, 02, 15),
                Location = "Library",
                Attendees = new()
            }
        };

        public IActionResult Index()
        {
            ViewData["Title"] = "Event Manager";
            ViewData["Heading"] = "Event Manager";

            return View(Events);
        }

        public IActionResult Manage(int id)
        {
            var selectedEvent = Events.FirstOrDefault(e => e.Id == id);
            if (selectedEvent == null)
            {
                return NotFound();
            }

            ViewData["Title"] = "Manage Attendees";
            ViewData["EventTitle"] = selectedEvent.Title;
            return View(selectedEvent);
        }


        [HttpPost]
        public IActionResult Signup(int id, Attendee attendee)
        {
            var selectedEvent = Events.FirstOrDefault(e => e.Id == id);
            if (selectedEvent == null)
            { 
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Manage Attendees";
                ViewData["EventTitle"] = selectedEvent.Title;
                ViewData["AttemptedName"] = attendee.Name;
                ViewData["AttemptedEmail"] = attendee.Email;
                return View("Manage", selectedEvent);
            }

            selectedEvent.Attendees.Add(attendee);
            return RedirectToAction(nameof(Manage), new { id });
        }
    }
}
