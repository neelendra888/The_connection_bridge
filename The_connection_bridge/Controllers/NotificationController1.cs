using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_connection_bridge.Data;

namespace The_connection_bridge.Controllers
{
    public class NotificationController : Controller
    {
        private readonly AppDbContext _context;

        public NotificationController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(HttpContext.Session.GetString("UserId")!);
        private string? GetRole() => HttpContext.Session.GetString("Role");

        // ─────────────────────────────────────────────
        // GET /Notification/Index
        // Sabhi notifications dikhao
        // ─────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            if (GetRole() == null)
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();

            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            // Saari unread notifications mark as read
            var unread = notifications.Where(n => !n.IsRead).ToList();
            foreach (var n in unread)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.Notifications = notifications;
            ViewBag.UnreadCount = unread.Count;
            return View();
        }

        // ─────────────────────────────────────────────
        // POST /Notification/MarkRead/{id}
        // Single notification mark as read
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            if (GetRole() == null)
                return RedirectToAction("Login", "Auth");

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == GetUserId());

            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────
        // POST /Notification/MarkAllRead
        // Sabhi notifications mark as read
        // ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            if (GetRole() == null)
                return RedirectToAction("Login", "Auth");

            var userId = GetUserId();
            var unread = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var n in unread)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "All notifications marked as read.";
            return RedirectToAction(nameof(Index));
        }
    }
}
