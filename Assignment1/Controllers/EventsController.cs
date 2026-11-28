using Assignment1.Data;
using Assignment1.Models;
using Assignment1.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Controllers
{
    [Route("events")]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobStorageService _blobStorage;

        public EventsController(ApplicationDbContext context, BlobStorageService blobStorage)
        {
            _context = context;
            _blobStorage = blobStorage;
        }

        [AllowAnonymous]
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Event Manager";
            var events = await _context.Events
                .Include(e => e.Attendees)
                .OrderBy(e => e.Date)
                .ToListAsync();
            return View(events);
        }


        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
            {
                return NotFound();
            }

            ViewData["Title"] = ev.Title;
            return View(ev);
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("create")]
        public IActionResult Create()
        {
            ViewData["Title"] = "Create Event";
            return View(new Event { Date = DateTime.Today.AddHours(10) });
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Description,Date,Location")] Event eventModel,
            IFormFile? bannerFile)
        {
            ValidateBanner(bannerFile, required: true);

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Create Event";
                return View(eventModel);
            }

            eventModel.BannerUrl = await _blobStorage.UploadBannerAsync(bannerFile!);
            _context.Events.Add(eventModel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("{id:int}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Edit Event";
            return View(ev);
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{id:int}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Title,Description,Date,Location")] Event eventModel,
            IFormFile? bannerFile)
        {
            if (id != eventModel.Id)
            {
                return NotFound();
            }

            var existing = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            ValidateBanner(bannerFile, required: false);
            if (!ModelState.IsValid)
            {
                eventModel.BannerUrl = existing.BannerUrl;
                ViewData["Title"] = "Edit Event";
                return View(eventModel);
            }

            existing.Title = eventModel.Title;
            existing.Description = eventModel.Description;
            existing.Date = eventModel.Date;
            existing.Location = eventModel.Location;

            if (bannerFile != null && bannerFile.Length > 0)
            {
                existing.BannerUrl = await _blobStorage.UploadBannerAsync(bannerFile);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("{id:int}/delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Delete Event";
            return View(ev);
        }


        [Authorize(Roles = "Organizer")]
        [HttpPost("{id:int}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
            {
                return NotFound();
            }

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private void ValidateBanner(IFormFile? bannerFile, bool required)
        {
            if (bannerFile == null || bannerFile.Length == 0)
            {
                if (required)
                {
                    ModelState.AddModelError("bannerFile", "A banner image is required.");
                }
                return;
            }
            if (!bannerFile.ContentType.StartsWith("image/"))
            {
                ModelState.AddModelError("bannerFile", "The banner must be an image file.");
            }
        }
    }
}
