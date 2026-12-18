using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_connection_bridge.Data;
using The_connection_bridge.Models;

namespace The_connection_bridge.Controllers
{
    public class LocationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LocationController> _logger;
        private readonly IConfiguration _config;

        public LocationController(AppDbContext context, ILogger<LocationController> logger, IConfiguration config)
        {
            _context = context;
            _logger = logger;
            _config = config;
        }

        private int GetUserId() => int.Parse(HttpContext.Session.GetString("UserId")!);
        private string? GetRole() => HttpContext.Session.GetString("Role");
        private string MapsKey() => _config["GoogleMaps:ApiKey"] ?? "";

        // GET /Location/History
        public async Task<IActionResult> History()
        {
            if (GetRole() != "Student")
                return RedirectToAction("Login", "Auth");

            var locations = await _context.Locations
                .Where(l => l.UserId == GetUserId())
                .OrderByDescending(l => l.RecordedAt)
                .Take(20)
                .ToListAsync();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.Locations = locations;
            ViewBag.MapsKey = MapsKey();
            return View();
        }

        // POST /Location/Share
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Share(double latitude, double longitude, string? address)
        {
            if (GetRole() != "Student")
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();

            _context.Locations.Add(new Location
            {
                UserId = userId,
                Latitude = latitude,
                Longitude = longitude,
                Address = address?.Trim(),
                RecordedAt = DateTime.UtcNow
            });

            _context.Activities.Add(new Activity
            {
                UserId = userId,
                ActivityType = "LocationUpdate",
                Description = $"Location shared: {address?.Trim() ?? $"{latitude:F4}, {longitude:F4}"}",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Location shared successfully!";
            return RedirectToAction("Index", "Student");
        }

        // GET /Location/Track/{studentId}
        public async Task<IActionResult> Track(int studentId)
        {
            if (GetRole() != "Parent")
                return RedirectToAction("Login", "Auth");

            var student = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == studentId && u.Role == "Student");

            if (student == null)
                return RedirectToAction("Index", "Parent");

            var locations = await _context.Locations
                .Where(l => l.UserId == studentId)
                .OrderByDescending(l => l.RecordedAt)
                .Take(20)
                .ToListAsync();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.Student = student;
            ViewBag.Locations = locations;
            ViewBag.LastLocation = locations.FirstOrDefault();
            ViewBag.MapsKey = MapsKey();
            return View();
        }

        // GET /Location/AllStudents
        public async Task<IActionResult> AllStudents()
        {
            if (GetRole() != "Parent")
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();

            var students = await _context.Users
                .Where(u => u.Role == "Student" && u.ParentId == userId)
                .ToListAsync();

            var studentLocations = new Dictionary<int, Location?>();
            foreach (var s in students)
            {
                var last = await _context.Locations
                    .Where(l => l.UserId == s.Id)
                    .OrderByDescending(l => l.RecordedAt)
                    .FirstOrDefaultAsync();
                studentLocations[s.Id] = last;
            }

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.Students = students;
            ViewBag.StudentLocations = studentLocations;
            return View();
        }
    }
}