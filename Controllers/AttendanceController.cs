using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Management_System.Data;
using School_Management_System.Models;
using School_Management_System.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace School_Management_System.Controllers
{
    public class AttendanceController : Controller
    {
  
        private readonly ApplicationDbContext _context;


        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsTeacher()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role != null && role.Equals("Teacher", StringComparison.OrdinalIgnoreCase);
        }

        // Displays the attendance sheet for a selected class and date.
        [HttpGet]
        public async Task<IActionResult> Index(int? classId, DateTime? date)
        {
 
            int? userId = HttpContext.Session.GetInt32("UserId");

 
            if (userId == null)
                return RedirectToAction("Login", "Account");

        
            if (!IsTeacher())
            {
                return RedirectToAction("Index", "Home");
            }

            var selectedDate = date ?? DateTime.Today;

            var classes = await _context.Classes.ToListAsync();

            var defaultClassId = classId ?? (classes.FirstOrDefault()?.Id ?? 0);

            // Create the ViewModel and send the selected class, date, and classes to the View.
            var viewModel = new AttendanceViewModel
            {
                SelectedClassId = defaultClassId,
                SelectedDate = selectedDate,
                Classes = classes
            };

            // Load students and their existing attendance records for the selected class.
            if (defaultClassId > 0)
            {
                var studentsInClass = await _context.Students
                    .Include(s => s.User)
                    .Where(s => s.ClassId == defaultClassId)
                    .ToListAsync();

                viewModel.TotalStudents = studentsInClass.Count;

                // Get attendance records for these students on the selected date.
                var existingAttendance = await _context.Attendances
                    .Where(a => a.Date.Date == selectedDate.Date && studentsInClass.Select(s => s.Id).Contains(a.StudentId))
                    .ToListAsync();

                // Build the attendance list that will be displayed in the View.
                foreach (var student in studentsInClass)
                {
                    var record = existingAttendance.FirstOrDefault(a => a.StudentId == student.Id);
                    var isPresent = record?.IsPresent ?? true;

                    viewModel.Students.Add(new StudentAttendanceItemViewModel
                    {
                        StudentId = student.Id,
                        FullName = student.User?.FullName ?? "Unknown",
                        StudentCode = student.StudentCode ?? $"STU-{student.Id:D3}",
                        IsPresent = isPresent
                    });

                    // Update the present and absent student counts.
                    if (isPresent) viewModel.TotalPresent++;
                    else viewModel.TotalAbsent++;
                }
            }

            return View(viewModel);
        }

        // Saves or updates attendance submitted by the Teacher.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAttendance(AttendanceViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!IsTeacher())
            {
                return RedirectToAction("Index", "Home");
            }

            // Make sure a valid class was selected.
            if (model.SelectedClassId <= 0)
            {
                TempData["Error"] = "Please select a valid class.";
                return RedirectToAction(nameof(Index));
            }

            // Get the IDs of students belonging to the selected class.
            var studentsInClassIds = await _context.Students
                .Where(s => s.ClassId == model.SelectedClassId)
                .Select(s => s.Id)
                .ToListAsync();

            if (model.Students != null)
            {
                foreach (var item in model.Students)
                {
                    // Check whether an attendance record already exists for this student and date.
                    var existingRecord = await _context.Attendances
                        .FirstOrDefaultAsync(a => a.StudentId == item.StudentId && a.Date.Date == model.SelectedDate.Date);

                    // Update the existing attendance record.
                    if (existingRecord != null)
                    {
                        existingRecord.IsPresent = item.IsPresent;
                        _context.Attendances.Update(existingRecord);
                    }
                    // Create a new attendance record if one doesn't exist.
                    else
                    {
                        _context.Attendances.Add(new Attendance
                        {
                            StudentId = item.StudentId,
                            Date = model.SelectedDate.Date,
                            IsPresent = item.IsPresent
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Attendance saved successfully!";

            // Return to the attendance sheet with the same class and date.
            return RedirectToAction(nameof(Index), new
            {
                classId = model.SelectedClassId,
                date = model.SelectedDate.ToString("yyyy-MM-dd")
            });
        }

        // Allows students or parents to view attendance records.
        public async Task<IActionResult> StudentAttendance()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            int currentUserId = userId.Value;

            // Get the current user's role from the Session.
            string currentRole = (HttpContext.Session.GetString("UserRole") ?? "").ToLower();

            Student student = null;

            // Find the student belonging to the logged-in parent.
            if (currentRole == "parent")
            {
                student = await _context.Students.Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Parent != null && s.Parent.UserId == currentUserId);
            }
            // Find the student account belonging to the logged-in student.
            else
            {
                student = await _context.Students.Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.UserId == currentUserId);
            }

            // Handle the case where no student was found.
            if (student == null)
            {
                ViewBag.Records = new List<Attendance>();
                ViewBag.StudentName = "Student";
                return View();
            }

            // Get this student's attendance records, newest first.
            var records = await _context.Attendances
                .Where(a => a.StudentId == student.Id)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            // Send the student name and attendance records to the View.
            ViewBag.StudentName = student.User?.FullName;
            ViewBag.Records = records;

            return View();
        }
    }
}
