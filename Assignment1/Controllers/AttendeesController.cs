using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Controllers
{
    [Route("events/{eventId:int}/attendees")]
    public class AttendeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet("")]
        public async Task<IActionResult> Index(int eventId)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == eventId);
            if (ev == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Attendees";
            return View(ev);
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("create")]
        public async Task<IActionResult> Create(int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId);
            if (ev == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Sign Up";
            ViewData["EventTitle"] = ev.Title;
            return View(new Attendee { EventId = eventId });
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int eventId, [Bind("Name,Email")] Attendee attendee)
        {
            var ev = await _context.Events.FindAsync(eventId);
            if (ev == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                attendee.EventId = eventId;
                ViewData["Title"] = "Sign Up";
                ViewData["EventTitle"] = ev.Title;
                return View(attendee);
            }
            attendee.Id = Guid.NewGuid().ToString();
            attendee.EventId = eventId;
            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Events", new { id = eventId });
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("{id}/edit")]
        public async Task<IActionResult> Edit(int eventId, string id)
        {
            var attendee = await FindAttendee(eventId, id);
            if (attendee == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Edit Attendee";
            ViewData["EventTitle"] = attendee.Event?.Title;
            return View(attendee);
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{id}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int eventId, string id, [Bind("Id,Name,Email")] Attendee attendee)
        {
            if (id != attendee.Id)
            {
                return NotFound();
            }
            var existing = await FindAttendee(eventId, id);
            if (existing == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                attendee.EventId = eventId;
                ViewData["Title"] = "Edit Attendee";
                ViewData["EventTitle"] = existing.Event?.Title;
                return View(attendee);
            }
            existing.Name = attendee.Name;
            existing.Email = attendee.Email;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { eventId });
        }


        [Authorize(Roles = "Organizer")]
        [HttpGet("{id}/delete")]
        public async Task<IActionResult> Delete(int eventId, string id)
        {
            var attendee = await FindAttendee(eventId, id);
            if (attendee == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Delete Attendee";
            ViewData["EventTitle"] = attendee.Event?.Title;
            return View(attendee);
        }


        [Authorize(Roles = "Organizer")]
        [HttpPost("{id}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int eventId, string id)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);
            if (attendee == null)
            {
                return NotFound();
            }
            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { eventId });
        }

        private Task<Attendee?> FindAttendee(int eventId, string id)
        {
            return _context.Attendees
                .Include(a => a.Event)
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);
        }

    }
}
