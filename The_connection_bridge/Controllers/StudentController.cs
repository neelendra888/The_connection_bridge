using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_connection_bridge.Data;
using The_connection_bridge.Models;

namespace The_connection_bridge.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StudentController> _logger;
        private readonly IConfiguration _config;

        public StudentController(AppDbContext context, ILogger<StudentController> logger, IConfiguration config)
        {
            _context = context;
            _logger = logger;
            _config = config;
        }

        private bool IsStudent() => HttpContext.Session.GetString("Role") == "Student";
        private int GetUserId() => int.Parse(HttpContext.Session.GetString("UserId")!);
        private string MapsKey() => _config["GoogleMaps:ApiKey"] ?? "";

        public async Task<IActionResult> Index()
        {
            if (!IsStudent())
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();

            var activities = await _context.Activities
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToListAsync();

            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .Take(5)
                .ToListAsync();

            var lastLocation = await _context.Locations
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.RecordedAt)
                .FirstOrDefaultAsync();

            var student = await _context.Users
                .Include(u => u.Parent)
                .FirstOrDefaultAsync(u => u.Id == userId);

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.Activities = activities;
            ViewBag.Notifications = notifications;
            ViewBag.LastLocation = lastLocation;
            ViewBag.ParentName = student?.Parent?.FullName;
            ViewBag.MapsKey = MapsKey();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLocation(double latitude, double longitude, string? address)
        {
            if (!IsStudent())
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();
            var userName = HttpContext.Session.GetString("UserName");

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

            var student = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (student?.ParentId != null)
            {
                _context.Notifications.Add(new Notification
                {
                    UserId = student.ParentId.Value,
                    Message = $"{userName} ne location share ki: {address?.Trim() ?? $"{latitude:F4} N, {longitude:F4} E"}",
                    NotificationType = "LocationAlert",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = student?.ParentId != null
                ? "Location shared! Your parent has been notified."
                : "Location shared!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmergencyAlert([FromForm] string? message)
        {
            if (!IsStudent())
                return Json(new { success = false });

            var userId = GetUserId();
            var userName = HttpContext.Session.GetString("UserName");

            var lastLocation = await _context.Locations
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.RecordedAt)
                .FirstOrDefaultAsync();

            string locationInfo = lastLocation != null
                ? $"{lastLocation.Address ?? $"{lastLocation.Latitude:F4}N, {lastLocation.Longitude:F4}E"}"
                : "Location unknown";

            string alertMessage = $"SOS EMERGENCY! {userName} ne SOS bheja hai! " +
                                  $"Last location: {locationInfo}." +
                                  (string.IsNullOrEmpty(message) ? "" : $" Message: {message}");

            var student = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (student?.ParentId != null)
            {
                _context.Notifications.Add(new Notification
                {
                    UserId = student.ParentId.Value,
                    Message = alertMessage,
                    NotificationType = "Emergency",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });

                _context.Activities.Add(new Activity
                {
                    UserId = userId,
                    ActivityType = "Emergency",
                    Description = $"SOS alert sent. {locationInfo}",
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return Json(new { success = true, location = locationInfo });
            }

            return Json(new { success = false, message = "No parent linked" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BatteryAlert([FromForm] int batteryLevel)
        {
            if (!IsStudent())
                return Json(new { success = false });

            var userId = GetUserId();
            var userName = HttpContext.Session.GetString("UserName");

            var recentAlert = await _context.Notifications
                .Where(n => n.NotificationType == "BatteryAlert"
                         && n.CreatedAt >= DateTime.UtcNow.AddMinutes(-30))
                .AnyAsync();

            if (recentAlert)
                return Json(new { success = false });

            var student = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (student?.ParentId != null)
            {
                _context.Notifications.Add(new Notification
                {
                    UserId = student.ParentId.Value,
                    Message = $"Battery Warning! {userName} ki battery sirf {batteryLevel}% reh gayi hai!",
                    NotificationType = "BatteryAlert",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}