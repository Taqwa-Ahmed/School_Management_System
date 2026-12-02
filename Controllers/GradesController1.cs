using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Management_System.Data;
using School_Management_System.Models;
using School_Management_System.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace School_Management_System.Controllers
{
    public class GradesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GradesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Gets grades for the selected subject, class, and exam.
        public async Task<IActionResult> Index(int? subjectId, int? classId, string? examName)
        {
            string userRole = HttpContext.Session.GetString("UserRole") ?? "";
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            if (string.IsNullOrEmpty(userRole))
                return RedirectToAction("Login", "Account");

            if (userRole == "Student")
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                if (student == null) return NotFound();
                return RedirectToAction(nameof(ReportCard), new { id = student.Id });
            }

            // Redirects parents to their linked student's report card.
            if (userRole == "Parent")
            {
                var parent = await _context.Parents.Include(p => p.Students).FirstOrDefaultAsync(p => p.UserId == userId);
                var firstStudent = parent?.Students.FirstOrDefault();
                if (firstStudent == null) return Content("No linked student found for this parent account.");
                return RedirectToAction(nameof(ReportCard), new { id = firstStudent.Id });
            }

            // Allows only admins and teachers to manage grades.
            if (userRole != "Admin" && userRole != "Teacher")
                return RedirectToAction("Login", "Account");

            var subjects = await _context.Subjects.Include(s => s.Teacher).ThenInclude(t => t.User).AsNoTracking().ToListAsync();
            ViewBag.Subjects = subjects;

            var classes = await _context.Classes.AsNoTracking().ToListAsync();
            ViewBag.Classes = classes;

            ViewBag.ExamNames = new List<string> { "Midterm", "Final" };

            // Selects the first subject by default.
            if (!subjectId.HasValue && subjects.Any())
            {
                subjectId = subjects.First().Id;
            }

            if (!subjectId.HasValue)
            {
                return View(new GradeEntryViewModel());
            }

            // Gets the selected subject from the database.
            var selectedSubject = await _context.Subjects
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == subjectId.Value);

            if (selectedSubject == null) return NotFound();

            string targetExamName = string.IsNullOrEmpty(examName) ? "Midterm" : examName;

            var studentsQuery = _context.Students.Include(s => s.User).AsNoTracking();

            // Filters the students by class when a class is selected.
            if (classId.HasValue && classId.Value > 0)
            {
                studentsQuery = studentsQuery.Where(s => s.ClassId == classId.Value);
            }

            // Loads the filtered students from the database.
            var studentsInSchool = await studentsQuery.ToListAsync();

            var existingGrades = await _context.Grades
                .Where(g => g.SubjectId == subjectId.Value && (g.ExamName == targetExamName || g.ExamName == targetExamName + " Exam"))
                .ToListAsync();

            // Creates a row for each student with their existing grade if available.
            var rows = studentsInSchool.Select(s => {
                var grade = existingGrades.FirstOrDefault(g => g.StudentId == s.Id);
                return new StudentGradeRow
                {
                    StudentId = s.Id,
                    StudentCode = s.StudentCode,
                    FullName = s.User?.FullName ?? "N/A",
                    Score = grade?.Score ?? 0.0,
                    LetterGrade = grade?.LetterGrade ?? "-"
                };
            }).ToList();

            // Calculates the average score, maximum score, pass count, and pass rate.
            double avgScore = rows.Any(r => r.Score > 0) ? Math.Round(rows.Where(r => r.Score > 0).Average(r => r.Score), 1) : 0.0;
            double maxScoreLimit = targetExamName.Equals("Midterm", StringComparison.OrdinalIgnoreCase) ? 40.0 : 60.0;
            int passCount = rows.Count(r => r.Score >= (maxScoreLimit * 0.5));
            int passRate = rows.Any() ? (int)Math.Round((double)passCount / rows.Count * 100.0) : 0;

            // Finds the highest grade and converts it to a letter grade.
            string topGradeLetter = "-";
            if (rows.Any(r => r.Score > 0))
            {
                var maxScore = rows.Max(r => r.Score);
                double pct = (maxScore / maxScoreLimit) * 100.0;
                topGradeLetter = pct switch
                {
                    >= 90 => "A+",
                    >= 80 => "B",
                    >= 70 => "C",
                    >= 60 => "D",
                    _ => "F"
                };
            }

            // Builds the view model containing the grade data and statistics.
            var viewModel = new GradeEntryViewModel
            {
                SubjectId = selectedSubject.Id,
                SubjectName = selectedSubject.Name,
                Students = rows,
                SelectedClassId = classId ?? 0,
                SelectedExamName = targetExamName,
                AverageScore = avgScore,
                PassRatePercentage = passRate,
                TopGrade = topGradeLetter
            };

            return View(viewModel);
        }

        // Saves or updates grades submitted by a teacher or admin.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveGrades(GradeEntryViewModel model)
        {
            string userRole = HttpContext.Session.GetString("UserRole") ?? "";

            if (userRole != "Admin" && userRole != "Teacher")
                return RedirectToAction("Login", "Account");

            // Determines the exam name and its maximum possible score.
            string targetExamName = string.IsNullOrEmpty(model.SelectedExamName) ? "Midterm" : model.SelectedExamName;
            double maxScoreForExam = targetExamName.Equals("Midterm", StringComparison.OrdinalIgnoreCase) ? 40.0 : 60.0;

            // Processes each student's submitted grade.
            foreach (var item in model.Students)
            {
                // Calculates the percentage and corresponding letter grade.
                double percentage = maxScoreForExam > 0 ? (item.Score / maxScoreForExam) * 100.0 : 0.0;
                string letter = percentage switch
                {
                    >= 90 => "A+",
                    >= 80 => "B",
                    >= 70 => "C",
                    >= 60 => "D",
                    _ => "F"
                };

                // Looks for an existing grade for this student, subject, and exam.
                var existingGrade = await _context.Grades
                    .FirstOrDefaultAsync(g => g.StudentId == item.StudentId && g.SubjectId == model.SubjectId && (g.ExamName == targetExamName || g.ExamName == targetExamName + " Exam"));

                // Updates the existing grade if one is found.
                if (existingGrade != null)
                {
                    existingGrade.Score = item.Score;
                    existingGrade.LetterGrade = letter;
                    existingGrade.ExamName = targetExamName;
                    _context.Update(existingGrade);
                }
                else
                {
                    // Creates a new grade if one does not already exist.
                    var newGrade = new Grade
                    {
                        StudentId = item.StudentId,
                        SubjectId = model.SubjectId,
                        ExamName = targetExamName,
                        Score = item.Score,
                        LetterGrade = letter
                    };
                    _context.Grades.Add(newGrade);
                }
            }

            // Saves all grade changes and returns to the grades page.
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Grades updated successfully!";
            return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId, classId = model.SelectedClassId, examName = targetExamName });
        }

        // Displays a list of students whose report cards can be viewed.
        public async Task<IActionResult> ReportCardList(string searchString, int? classId)
        {
            string userRole = HttpContext.Session.GetString("UserRole") ?? "";

            if (userRole != "Admin" && userRole != "Teacher")
                return RedirectToAction("Login", "Account");

            //filtering
            var classes = await _context.Classes.AsNoTracking().ToListAsync();
            ViewBag.Classes = classes;

            // Builds a query for students with their users and classes.
            var studentsQuery = _context.Students
                .Include(s => s.User)
                .Include(s => s.Class)
                .AsNoTracking();

            // Filters students by name or student code.
            if (!string.IsNullOrEmpty(searchString))
            {
                studentsQuery = studentsQuery.Where(s => (s.User != null && s.User.FullName.Contains(searchString)) || s.StudentCode.Contains(searchString));
            }

            // Filters students by class.
            if (classId.HasValue && classId.Value > 0)
            {
                studentsQuery = studentsQuery.Where(s => s.ClassId == classId.Value);
            }

            // Loads the filtered students and stores the selected filters.
            var students = await studentsQuery.ToListAsync();
            ViewBag.SelectedClassId = classId;
            ViewBag.SearchString = searchString;

            return View(students);
        }

        // Displays the report card for a specific student.
        public async Task<IActionResult> ReportCard(int id)
        {
            // Gets the current user's role and ID from the session.
            string userRole = HttpContext.Session.GetString("UserRole") ?? "";
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            // Redirects users who are not logged in.
            if (string.IsNullOrEmpty(userRole))
                return RedirectToAction("Login", "Account");

            // Makes sure a student can only view their own report card.
            if (userRole == "Student")
            {
                var studentRecord = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                if (studentRecord == null) return NotFound();
                id = studentRecord.Id;
            }
            // Makes sure a parent can only view a linked student's report card.
            else if (userRole == "Parent")
            {
                var parent = await _context.Parents.Include(p => p.Students).FirstOrDefaultAsync(p => p.UserId == userId);
                var linkedStudentIds = parent?.Students.Select(s => s.Id).ToList() ?? new List<int>();

                if (!linkedStudentIds.Contains(id))
                {
                    var firstChild = parent?.Students.FirstOrDefault();
                    if (firstChild == null) return Content("No linked student found.");
                    id = firstChild.Id;
                }
            }
            // Allows only admins and teachers to access other students' report cards.
            else if (userRole != "Admin" && userRole != "Teacher")
            {
                return RedirectToAction("Login", "Account");
            }

            // Loads the student with their user, class, and grades.
            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Class)
                .Include(s => s.Grades)
                    .ThenInclude(g => g.Subject)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            // Combines each subject's Midterm and Final scores into a score out of 100.
            var gradeDetails = student.Grades
                .GroupBy(g => g.SubjectId)
                .Select(group => {
                    double totalSubjectScore = group.Sum(g => g.Score);
                    string subName = group.First().Subject?.Name ?? "General";
                    string letter = totalSubjectScore >= 90 ? "A+" : totalSubjectScore >= 80 ? "B" : totalSubjectScore >= 70 ? "C" : totalSubjectScore >= 60 ? "D" : "F";

                    return new SubjectGradeDetail
                    {
                        SubjectName = subName,
                        Score = Math.Round(totalSubjectScore, 1),
                        LetterGrade = letter
                    };
                }).ToList();

            // Calculates the student's total score, percentage, and pass status.
            double totalScore = gradeDetails.Sum(g => g.Score);
            double maxPossible = gradeDetails.Count * 100.0;
            double percentage = maxPossible > 0 ? Math.Round((totalScore / maxPossible) * 100.0, 1) : 0.0;
            bool isPassing = percentage >= 50.0;

            // Converts the overall percentage into a letter grade.
            string overallLetter = percentage switch
            {
                >= 90 => "A+",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };

            // Builds the report card view model for the selected student.
            var viewModel = new ReportCardViewModel
            {
                StudentName = student.User?.FullName ?? "N/A",
                StudentCode = student.StudentCode,
                ClassName = student.Class?.Name ?? "Unassigned",
                Subjects = gradeDetails,
                TotalScore = totalScore,
                MaxPossibleScore = maxPossible,
                Percentage = percentage,
                OverallGrade = overallLetter,
                IsPassing = isPassing
            };

            return View(viewModel);
        }
    }
}

