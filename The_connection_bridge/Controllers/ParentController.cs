using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_connection_bridge.Data;

namespace The_connection_bridge.Controllers
{
    public class ParentController : Controller
    {
        private readonly AppDbContext _context;

        public ParentController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsParent() => HttpContext.Session.GetString("Role") == "Parent";
        private int GetUserId() => int.Parse(HttpContext.Session.GetString("UserId")!);

        public async Task<IActionResult> Index()
        {
            if (!IsParent())
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();

            // Sirf linked students ki activities
            var linkedStudentIds = await _context.Users
                .Where(u => u.Role == "Student" && u.ParentId == userId)
                .Select(u => u.Id)
                .ToListAsync();

            var activities = await _context.Activities
                .Where(a => linkedStudentIds.Contains(a.UserId))
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToListAsync();

            var unreadCount = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .CountAsync();

            // Sirf linked students ki last location
            var lastLocation = await _context.Locations
                .Where(l => linkedStudentIds.Contains(l.UserId))
                .OrderByDescending(l => l.RecordedAt)
                .FirstOrDefaultAsync();

            // Linked students ki list
            var linkedStudents = await _context.Users
                .Where(u => u.Role == "Student" && u.ParentId == userId)
                .ToListAsync();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.InviteCode = HttpContext.Session.GetString("InviteCode");
            ViewBag.Activities = activities;
            ViewBag.UnreadCount = unreadCount;
            ViewBag.LastLocation = lastLocation;
            ViewBag.LinkedStudents = linkedStudents;
            return View();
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