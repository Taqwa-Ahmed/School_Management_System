using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Management_System.Data;
using School_Management_System.Models;
using School_Management_System.ViewModels;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace School_Management_System.Controllers
{
    public class AccountController : Controller
    {
        // Database Context for accessing application data
        private readonly ApplicationDbContext _context;

        // Password Hasher used for secure password hashing and verification
        private readonly PasswordHasher<User> _passwordHasher =
            new PasswordHasher<User>();

        // Constructor Injection
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================
        // LOGIN PAGE (GET)
        // =========================================
        [HttpGet]
        public IActionResult Login()
        {
            // If user already logged in, redirect to Dashboard
            if (HttpContext.Session.GetInt32("UserId").HasValue)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            // Show Login View
            return View();
        }

        // =========================================
        // LOGIN PROCESS (POST)
        // =========================================
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            // Validate incoming form data
            if (!ModelState.IsValid)
                return View(model);

            // Normalize email to avoid case-sensitive issues
            string trimmedEmail = model.Email.Trim().ToLower();

            // Retrieve user and related role from database
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(x => x.Email.ToLower() == trimmedEmail);

            // If user not found show error
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                return View(model);
            }

            // Verify password using ASP.NET Identity Hasher
            var verificationResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    model.Password);

            bool isPasswordValid =
                verificationResult == PasswordVerificationResult.Success;

            // Support old SHA256 accounts
            if (!isPasswordValid)
            {
                string oldSha256Hash = HashPassword(model.Password);

                // If old password matches
                if (user.PasswordHash == oldSha256Hash)
                {
                    isPasswordValid = true;

                    // Upgrade old password to Identity PasswordHasher
                    user.PasswordHash =
                        _passwordHasher.HashPassword(user, model.Password);

                    _context.SaveChanges();
                }
            }

            // Reject login if password still invalid
            if (!isPasswordValid)
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                return View(model);
            }

            // =========================================
            // CREATE USER SESSION
            // =========================================

            HttpContext.Session.SetInt32("UserId", user.Id);

            // Store user name for UI display
            HttpContext.Session.SetString("UserName", user.FullName);

            // Store full name
            HttpContext.Session.SetString("FullName", user.FullName);

            // Store RoleId
            HttpContext.Session.SetInt32("RoleId", user.RoleId);

            // Determine role name from Role table or RoleId
            string roleName = user.Role?.Name ?? user.RoleId switch
            {
                1 => "Admin",
                2 => "Teacher",
                3 => "Student",
                4 => "Parent",
                _ => "Student"
            };

            // Store role in Session
            HttpContext.Session.SetString("UserRole", roleName);

            // Redirect Parent users to Parent Portal
            if (roleName == "Parent")
            {
                return RedirectToAction("Index", "ParentPortal");
            }

            // Redirect all other roles to Dashboard
            return RedirectToAction("Index", "Dashboard");
        }

        // =========================================
        // REGISTER PAGE (GET)
        // =========================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // =========================================
        // REGISTER PROCESS (POST)
        // =========================================
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            // Validate registration data
            if (!ModelState.IsValid)
                return View(model);

            // Normalize email
            string trimmedEmail = model.Email.Trim().ToLower();

            // Prevent duplicate email registration
            if (_context.Users.Any(x => x.Email.ToLower() == trimmedEmail))
            {
                ModelState.AddModelError("", "Email already exists");
                return View(model);
            }

            // Assign role based on selected user type
            int roleId = model.UserType switch
            {
                "Student" => 3,
                "Parent" => 4,
                _ => 3
            };

            // Create User object
            var user = new User
            {
                FullName = model.FullName,
                Email = trimmedEmail,
                Phone = model.Phone,
                CreatedAt = DateTime.Now,
                IsActive = true,
                RoleId = roleId
            };

            // Hash password before saving
            user.PasswordHash =
                _passwordHasher.HashPassword(user, model.Password);

            // Save user to database
            _context.Users.Add(user);
            _context.SaveChanges();

            // =========================================
            // CREATE RELATED ENTITIES
            // =========================================

            // Create Student record automatically
            if (roleId == 3)
            {
                var student = new Student
                {
                    UserId = user.Id,

                    // Generate unique student code
                    StudentCode = $"STU-{DateTime.Now.Year}-{user.Id:D3}",

                    // Default date of birth
                    DateOfBirth = DateTime.Today.AddYears(-15),

                    // Student will be assigned class later
                    ClassId = null
                };

                _context.Students.Add(student);
                _context.SaveChanges();
            }

            // Create Parent record automatically
            else if (roleId == 4)
            {
                var parent = new Parent
                {
                    UserId = user.Id
                };

                _context.Parents.Add(parent);
                _context.SaveChanges();
            }

            // Success message displayed after redirect
            TempData["SuccessMessage"] =
                "Account created successfully. Please login.";

            // Redirect user to Login page
            return RedirectToAction("Login");
        }

        // =========================================
        // LOGOUT
        // =========================================
        public IActionResult Logout()
        {
            // Remove all Session data
            HttpContext.Session.Clear();

            // Redirect back to Login page
            return RedirectToAction("Login", "Account");
        }

        // =========================================
        // LEGACY SHA256 PASSWORD HASHING
        // =========================================
        private string HashPassword(string password)
        {
            // Create SHA256 object
            using var sha = SHA256.Create();

            // Convert password into hash bytes
            var bytes =
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(password));

            // Convert bytes to Base64 string
            return Convert.ToBase64String(bytes);
        }
    }
}