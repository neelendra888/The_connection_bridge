using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_connection_bridge.Data;
using The_connection_bridge.Models;
using The_connection_bridge.ViewModels;

namespace The_connection_bridge.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext context, ILogger<AuthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ── Login ────────────────────────────────────
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserId") != null)
                return RedirectToDashboard(HttpContext.Session.GetString("Role"));
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email.ToLower().Trim());

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                _logger.LogWarning("Failed login: {Email}", model.Email);
                return View(model);
            }

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            // Parent ka invite code session mein save karo taaki dashboard pe dikha sakein
            if (user.Role == "Parent" && user.InviteCode != null)
                HttpContext.Session.SetString("InviteCode", user.InviteCode);

            _logger.LogInformation("User {UserId} logged in as {Role}", user.Id, user.Role);
            return RedirectToDashboard(user.Role);
        }

        // ── Register Parent ──────────────────────────
        [HttpGet]
        public IActionResult RegisterParent() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterParent(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email.ToLower().Trim()))
            {
                ModelState.AddModelError("Email", "Email already exists.");
                return View(model);
            }

            // Unique 6 char invite code generate karo
            string inviteCode;
            do
            {
                inviteCode = GenerateInviteCode();
            } while (await _context.Users.AnyAsync(u => u.InviteCode == inviteCode));

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.ToLower().Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password, workFactor: 12),
                Role = "Parent",
                InviteCode = inviteCode,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Parent registered: {UserId}, InviteCode: {Code}", user.Id, inviteCode);

            TempData["Success"] = $"Account created! Your invite code is: {inviteCode} — Share this with your child.";
            return RedirectToAction(nameof(Login));
        }

        // ── Register Student ─────────────────────────
        [HttpGet]
        public IActionResult RegisterStudent() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterStudent(RegisterStudentViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email.ToLower().Trim()))
            {
                ModelState.AddModelError("Email", "Email already exists.");
                return View(model);
            }

            // Invite code se parent dhundho
            var parent = await _context.Users
                .FirstOrDefaultAsync(u => u.InviteCode == model.InviteCode.Trim().ToUpper()
                                       && u.Role == "Parent");

            if (parent == null)
            {
                ModelState.AddModelError("InviteCode", "Invalid invite code. Please ask your parent for the correct code.");
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.ToLower().Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password, workFactor: 12),
                Role = "Student",
                ParentId = parent.Id,   // link to parent
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Student {UserId} linked to Parent {ParentId}", user.Id, parent.Id);

            TempData["Success"] = $"Account created! You are now linked to {parent.FullName}.";
            return RedirectToAction(nameof(Login));
        }

        // ── Logout ───────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        // ── Helpers ──────────────────────────────────
        private static string GenerateInviteCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private IActionResult RedirectToDashboard(string? role) => role switch
        {
            "Parent" => RedirectToAction("Index", "Parent"),
            "Student" => RedirectToAction("Index", "Student"),
            _ => RedirectToAction("Index", "Home")
        };
    }
}