using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using School_Management_System.Data;
using School_Management_System.Models;
using System.Security.Cryptography;
using System.Text;

namespace School_Management_System.Controllers
{
    public class UsersController : Controller
    {
        // Database Context for accessing Users and Roles tables
        private readonly ApplicationDbContext _context;

        // Constructor Injection
        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================
        // USERS LIST + SEARCH + DASHBOARD STATISTICS
        // =========================================
        public async Task<IActionResult> Index(string? search)
        {
            // Load users with their related Role data
            var users = _context.Users
                .Include(u => u.Role)
                .AsQueryable();

            // Apply search filter by Full Name or Email
            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u =>
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search));
            }

            // Calculate total users count
            ViewBag.TotalUsers =
                await _context.Users.CountAsync();

            // Calculate active users count
            ViewBag.ActiveUsers =
                await _context.Users.CountAsync(x => x.IsActive);

            // Count Admin users
            ViewBag.Admins = await _context.Users
                .Include(x => x.Role)
                .CountAsync(x => x.Role.Name == "Admin");

            // Count Teacher users
            ViewBag.Teachers = await _context.Users
                .Include(x => x.Role)
                .CountAsync(x => x.Role.Name == "Teacher");

            // Send users list to View
            return View(await users.ToListAsync());
        }

        // =========================================
        // SHOW CREATE USER FORM
        // =========================================
        public IActionResult Create()
        {
            // Load roles into dropdown list
            ViewBag.RoleId = new SelectList(
                _context.Roles.ToList(),
                "Id",
                "Name"
            );

            return View();
        }

        // =========================================
        // CREATE NEW USER
        // =========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user)
        {
            // Remove Role validation because only RoleId is submitted
            ModelState.Remove("Role");

            // Validate submitted form
            if (ModelState.IsValid)
            {
                // Store creation date
                user.CreatedAt = DateTime.Now;

                // Generate default password if no password entered
                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                {
                    user.PasswordHash =
                        HashPassword("TempPassword123");
                }
                else
                {
                    // Hash entered password before saving
                    user.PasswordHash =
                        HashPassword(user.PasswordHash);
                }

                // Add user to database
                _context.Users.Add(user);

                // Save changes
                await _context.SaveChangesAsync();

                // Success message
                TempData["SuccessMessage"] =
                    "User added successfully.";

                return RedirectToAction(nameof(Index));
            }

            // Reload roles dropdown if validation fails
            ViewBag.RoleId = new SelectList(
                _context.Roles.ToList(),
                "Id",
                "Name",
                user.RoleId
            );

            return View(user);
        }

        // =========================================
        // LOAD USER FOR EDITING
        // =========================================
        public async Task<IActionResult> Edit(int id)
        {
            // Find user by ID
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            // Clear password field before displaying form
            user.PasswordHash = "";

            // Reload roles dropdown
            ViewBag.RoleId = new SelectList(
                _context.Roles.ToList(),
                "Id",
                "Name",
                user.RoleId
            );

            return View(user);
        }

        // =========================================
        // UPDATE USER DATA
        // =========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user)
        {
            // Ensure route id matches user id
            if (id != user.Id)
                return NotFound();

            // Load existing user from database
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == id);

            if (existingUser == null)
                return NotFound();

            // Update basic user information
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.Phone = user.Phone;
            existingUser.RoleId = user.RoleId;
            existingUser.IsActive = user.IsActive;

            // Update password only if new password entered
            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                existingUser.PasswordHash =
                    HashPassword(user.PasswordHash);
            }

            // Save modifications
            await _context.SaveChangesAsync();

            // Success notification
            TempData["SuccessMessage"] =
                "User updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // SHOW DELETE CONFIRMATION PAGE
        // =========================================
        public async Task<IActionResult> Delete(int id)
        {
            // Load user and related role
            var user = await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // =========================================
        // DELETE USER FROM DATABASE
        // =========================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Find user record
            var user = await _context.Users.FindAsync(id);

            if (user != null)
            {
                // Remove user from database
                _context.Users.Remove(user);

                // Save deletion
                await _context.SaveChangesAsync();

                // Success notification
                TempData["SuccessMessage"] =
                    "User deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // PASSWORD HASHING METHOD
        // =========================================
        private string HashPassword(string password)
        {
            // Create SHA256 hashing object
            using var sha = SHA256.Create();

            // Convert password text to encrypted bytes
            var bytes = sha.ComputeHash(
                Encoding.UTF8.GetBytes(password)
            );

            // Convert bytes to Base64 string for database storage
            return Convert.ToBase64String(bytes);
        }
    }
}