using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_connection_bridge.Data;

namespace The_connection_bridge.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(HttpContext.Session.GetString("UserId")!);
        private string? GetRole() => HttpContext.Session.GetString("Role");

        // ─────────────────────────────────────────────
        // GET /Dashboard/Index
        // Role ke hisaab se summary dikhao
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var role = GetRole();
            if (role == null)
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();

            if (role == "Parent")
            {
                // Linked students
                var linkedStudentIds = await _context.Users
                    .Where(u => u.Role == "Student" && u.ParentId == userId)
                    .Select(u => u.Id)
                    .ToListAsync();

                var linkedStudents = await _context.Users
                    .Where(u => u.Role == "Student" && u.ParentId == userId)
                    .ToListAsync();

                // Total activities from all linked students
                var totalActivities = await _context.Activities
                    .Where(a => linkedStudentIds.Contains(a.UserId))
                    .CountAsync();

                // Recent 5 activities
                var recentActivities = await _context.Activities
                    .Where(a => linkedStudentIds.Contains(a.UserId))
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(5)
                    .ToListAsync();

                // Unread notifications
                var unreadCount = await _context.Notifications
                    .Where(n => n.UserId == userId && !n.IsRead)
                    .CountAsync();

                // Total locations shared
                var totalLocations = await _context.Locations
                    .Where(l => linkedStudentIds.Contains(l.UserId))
                    .CountAsync();

                // Last location of each student
                var studentLastLocations = new Dictionary<int, The_connection_bridge.Models.Location?>();
                foreach (var sid in linkedStudentIds)
                {
                    var last = await _context.Locations
                        .Where(l => l.UserId == sid)
                        .OrderByDescending(l => l.RecordedAt)
                        .FirstOrDefaultAsync();
                    studentLastLocations[sid] = last;
                }

                ViewBag.UserName = HttpContext.Session.GetString("UserName");
                ViewBag.InviteCode = HttpContext.Session.GetString("InviteCode");
                ViewBag.LinkedStudents = linkedStudents;
                ViewBag.TotalActivities = totalActivities;
                ViewBag.RecentActivities = recentActivities;
                ViewBag.UnreadCount = unreadCount;
                ViewBag.TotalLocations = totalLocations;
                ViewBag.StudentLastLocations = studentLastLocations;
            }
            else if (role == "Student")
            {
                var totalActivities = await _context.Activities
                    .Where(a => a.UserId == userId)
                    .CountAsync();

                var recentActivities = await _context.Activities
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(5)
                    .ToListAsync();

                var totalLocations = await _context.Locations
                    .Where(l => l.UserId == userId)
                    .CountAsync();

                var lastLocation = await _context.Locations
                    .Where(l => l.UserId == userId)
                    .OrderByDescending(l => l.RecordedAt)
                    .FirstOrDefaultAsync();

                var unreadNotifications = await _context.Notifications
                    .Where(n => n.UserId == userId && !n.IsRead)
                    .CountAsync();

                // Linked parent info
                var student = await _context.Users
                    .Include(u => u.Parent)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                ViewBag.UserName = HttpContext.Session.GetString("UserName");
                ViewBag.TotalActivities = totalActivities;
                ViewBag.RecentActivities = recentActivities;
                ViewBag.TotalLocations = totalLocations;
                ViewBag.LastLocation = lastLocation;
                ViewBag.UnreadNotifications = unreadNotifications;
                ViewBag.ParentName = student?.Parent?.FullName;
                ViewBag.ParentEmail = student?.Parent?.Email;
            }

            return View();
        }
    }
}
