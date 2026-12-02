using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Management_System.Data;
using School_Management_System.Models;
using School_Management_System.ViewModels;

namespace School_Management_System.Controllers
{
    public class ClassesController : Controller
    {
        private const int PageSize = 6; // Sets the number of classes shown per page.

        private readonly ApplicationDbContext _context;

        public ClassesController(ApplicationDbContext context)
        {
            _context = context; // Stores the database context for later use.
        }

        // Checks if the current user is logged in.
        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        // Displays the classes list with search, filter, sorting, and pagination.
        public async Task<IActionResult> Index(string? searchTerm, string? gradeLevelFilter, string? sortBy, int page = 1)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            page = Math.Max(1, page);

            // Builds the query and loads students, subjects, and teachers.
            var query = _context.Classes
                .AsNoTracking()
                .Include(c => c.Students)
                .Include(c => c.Subjects)
                    .ThenInclude(s => s.Teacher)
                        .ThenInclude(t => t!.User)
                .AsQueryable();

            // Filters classes based on the search text.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = $"%{searchTerm.Trim()}%";

                query = query.Where(c =>
                    EF.Functions.Like(c.Name, term) ||
                    EF.Functions.Like(c.GradeLevel, term) ||
                    (c.Room != null && EF.Functions.Like(c.Room, term)));
            }

            // Filters classes by grade level.
            if (!string.IsNullOrWhiteSpace(gradeLevelFilter))
            {
                query = query.Where(c => c.GradeLevel == gradeLevelFilter);
            }

            // Sorts the classes according to the selected option.
            query = sortBy switch
            {
                "name_desc" => query.OrderByDescending(c => c.Name),
                "students" => query.OrderBy(c => c.Students.Count),
                "students_desc" => query.OrderByDescending(c => c.Students.Count),
                "subjects" => query.OrderBy(c => c.Subjects.Count),
                "subjects_desc" => query.OrderByDescending(c => c.Subjects.Count),
                _ => query.OrderBy(c => c.Name)
            };

            // Calculates the number of pages and keeps the requested page valid.
            int totalFiltered = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalFiltered / (double)PageSize);

            if (totalPages < 1)
                totalPages = 1;

            page = Math.Min(page, totalPages);

            // Gets only the classes needed for the current page.
            var classItems = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            // Converts class entities into card view models for the page.
            var cardViewModels = classItems.Select(c => new ClassCardViewModel
            {
                Id = c.Id,
                Name = c.Name,
                GradeLevel = c.GradeLevel,
                Room = c.Room,
                StudentsCount = c.Students.Count,
                SubjectsCount = c.Subjects.Count,
                SubjectNames = c.Subjects
                    .OrderBy(s => s.Name)
                    .Select(s => s.Name)
                    .ToList(),

                // Gets the teachers assigned to the class subjects.
                Teachers = c.Subjects
                    .Where(s => s.Teacher != null)
                    .Select(s => s.Teacher!)
                    .DistinctBy(t => t.Id)
                    .Select(t => new TeacherAvatarItem
                    {
                        Id = t.Id,
                        FullName = t.User.FullName,
                        ImageUrl = t.ProfilePictureUrl
                    })
                    .ToList()
            }).ToList();

            // Gets statistics for all classes, not only the current page.
            var allStudentCount = await _context.Students.CountAsync();
            var allClassCount = await _context.Classes.CountAsync();

            // Creates the view model containing the classes and page information.
            var viewModel = new ClassListViewModel
            {
                Classes = cardViewModels,
                TotalClasses = allClassCount,
                TotalStudents = allStudentCount,
                UniqueSubjects = await _context.Subjects.CountAsync(),
                AvgClassSize = allClassCount > 0
                    ? Math.Round(allStudentCount / (double)allClassCount, 0)
                    : 0,
                SearchTerm = searchTerm,
                GradeLevelFilter = gradeLevelFilter,
                SortBy = sortBy,
                CurrentPage = page,
                TotalPages = totalPages,

                // Gets the unique grade levels for the filter dropdown.
                GradeLevels = await _context.Classes
                    .AsNoTracking()
                    .Select(c => c.GradeLevel)
                    .Distinct()
                    .OrderBy(g => g)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // Displays the details of one class.
        public async Task<IActionResult> Details(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Gets the class with its students, subjects, and teachers.
            var classEntity = await _context.Classes
                .AsNoTracking()
                .Include(c => c.Students)
                    .ThenInclude(s => s.User)
                .Include(c => c.Subjects)
                    .ThenInclude(s => s.Teacher)
                        .ThenInclude(t => t!.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Redirects back if the class does not exist.
            if (classEntity == null)
            {
                TempData["ErrorMessage"] = "Class not found.";
                return RedirectToAction(nameof(Index));
            }

            // Converts the class data into a details view model.
            var viewModel = new ClassDetailsViewModel
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                GradeLevel = classEntity.GradeLevel,
                Room = classEntity.Room,
                Description = classEntity.Description,
                StudentsCount = classEntity.Students.Count,
                SubjectsCount = classEntity.Subjects.Count,

                // Creates the student rows shown in the class details.
                Students = classEntity.Students
                    .OrderBy(s => s.User.FullName)
                    .Select(s => new StudentRowItem
                    {
                        Id = s.Id,
                        StudentCode = s.StudentCode,
                        FullName = s.User.FullName,
                        Email = s.User.Email
                    })
                    .ToList(),

                // Creates the subject rows shown in the class details.
                ClassSubjects = classEntity.Subjects
                    .OrderBy(s => s.Name)
                    .Select(s => new ClassSubjectRowItem
                    {
                        SubjectId = s.Id,
                        SubjectName = s.Name,
                        SubjectCode = s.Code,
                        TeacherId = s.TeacherId,
                        TeacherName = s.Teacher != null
                            ? s.Teacher.User.FullName
                            : null,
                        TeacherImageUrl = s.Teacher?.ProfilePictureUrl
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        // Displays the create class form.
        public IActionResult Create()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Loads the available subjects into the form.
            return View(new ClassFormViewModel
            {
                AvailableSubjects = GetAvailableSubjects()
            });
        }

        // Creates a new class from the submitted form.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassFormViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Checks that the class name is not already used.
            var normalized = model.Name?.Trim() ?? string.Empty;

            if (await _context.Classes.AnyAsync(
                c => c.Name.ToLower() == normalized.ToLower()))
            {
                ModelState.AddModelError(
                    "Name",
                    "A class with this name already exists.");
            }

            // Returns the form if validation fails.
            if (!ModelState.IsValid)
            {
                model.AvailableSubjects = GetAvailableSubjects();
                TempData["ErrorMessage"] = "Please fix the errors in the form.";
                return View(model);
            }

            // Creates the new class entity from the view model.
            var newClass = new Class
            {
                Name = normalized,
                GradeLevel = model.GradeLevel.Trim(),
                Room = model.Room?.Trim(),
                Capacity = model.Capacity,
                Description = model.Description?.Trim()
            };

            // Attaches the selected subjects to the new class.
            if (model.SelectedSubjectIds.Any())
            {
                var subjects = await _context.Subjects
                    .Where(s => model.SelectedSubjectIds.Contains(s.Id))
                    .ToListAsync();

                newClass.Subjects = subjects;
            }

            // Saves the new class to the database.
            _context.Classes.Add(newClass);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Class \"{newClass.Name}\" created successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Displays the edit form for a class.
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Gets the class and its currently assigned subjects.
            var classEntity = await _context.Classes
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classEntity == null)
                return NotFound();

            // Fills the form view model with the existing class data.
            return View(new ClassFormViewModel
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                GradeLevel = classEntity.GradeLevel,
                Room = classEntity.Room,
                Capacity = classEntity.Capacity,
                Description = classEntity.Description,
                SelectedSubjectIds = classEntity.Subjects
                    .Select(s => s.Id)
                    .ToList(),
                AvailableSubjects = GetAvailableSubjects()
            });
        }

        // Updates an existing class from the submitted form.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClassFormViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Makes sure the URL id matches the form id.
            if (id != model.Id)
                return NotFound();

            // Checks that another class does not already use the same name.
            var normalized = model.Name?.Trim() ?? string.Empty;

            if (await _context.Classes.AnyAsync(
                c => c.Id != id &&
                     c.Name.ToLower() == normalized.ToLower()))
            {
                ModelState.AddModelError(
                    "Name",
                    "A class with this name already exists.");
            }

            // Returns the form if validation fails.
            if (!ModelState.IsValid)
            {
                model.AvailableSubjects = GetAvailableSubjects();
                TempData["ErrorMessage"] = "Please fix the errors in the form.";
                return View(model);
            }

            // Gets the existing class from the database.
            var classEntity = await _context.Classes
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classEntity == null)
                return NotFound();

            // Updates the class properties.
            classEntity.Name = normalized;
            classEntity.GradeLevel = model.GradeLevel.Trim();
            classEntity.Room = model.Room?.Trim();
            classEntity.Capacity = model.Capacity;
            classEntity.Description = model.Description?.Trim();

            // Updates the subjects assigned to the class.
            var selectedSubjects = await _context.Subjects
                .Where(s => model.SelectedSubjectIds.Contains(s.Id))
                .ToListAsync();

            classEntity.Subjects = selectedSubjects;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Class updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Displays the form for assigning a subject to a class.
        public async Task<IActionResult> AssignSubject(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Gets the class and its currently attached subjects.
            var classEntity = await _context.Classes
                .AsNoTracking()
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classEntity == null)
                return NotFound();

            var attachedIds = classEntity.Subjects
                .Select(s => s.Id)
                .ToList();

            // Builds the assign-subject form with available subjects and teachers.
            var viewModel = new ClassAssignSubjectViewModel
            {
                ClassId = classEntity.Id,
                ClassName = classEntity.Name,
                AvailableSubjects = await _context.Subjects
                    .AsNoTracking()
                    .Where(s => !attachedIds.Contains(s.Id))
                    .OrderBy(s => s.Name)
                    .ToListAsync(),
                AvailableTeachers = await GetTeacherOptionsAsync()
            };

            return View(viewModel);
        }

        // Assigns an existing or new subject to a class.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignSubject(
            int id,
            ClassAssignSubjectViewModel model)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            if (id != model.ClassId)
                return NotFound();

            // Gets the class with its current subjects.
            var classEntity = await _context.Classes
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classEntity == null)
                return NotFound();

            Subject? subject = null;

            // Finds the new subject or creates it if it does not exist.
            if (!string.IsNullOrWhiteSpace(model.NewSubjectName))
            {
                var name = model.NewSubjectName.Trim();

                subject = await _context.Subjects
                    .FirstOrDefaultAsync(
                        s => s.Name.ToLower() == name.ToLower());

                if (subject == null)
                {
                    subject = new Subject { Name = name };
                    _context.Subjects.Add(subject);
                    await _context.SaveChangesAsync();
                }
            }
            // Finds the selected existing subject.
            else if (model.SubjectId.HasValue)
            {
                subject = await _context.Subjects
                    .FirstOrDefaultAsync(
                        s => s.Id == model.SubjectId.Value);
            }

            // Validates that a subject was selected and is not already attached.
            if (subject == null)
            {
                ModelState.AddModelError(
                    "SubjectId",
                    "Choose an existing subject or type a new subject name.");
            }
            else if (classEntity.Subjects.Any(s => s.Id == subject!.Id))
            {
                ModelState.AddModelError(
                    "SubjectId",
                    $"\"{subject.Name}\" is already attached to this class.");
            }

            // Reloads the form data if validation fails.
            if (!ModelState.IsValid)
            {
                var attachedIds = classEntity.Subjects
                    .Select(s => s.Id)
                    .ToList();

                model.ClassName = classEntity.Name;

                model.AvailableSubjects = await _context.Subjects
                    .AsNoTracking()
                    .Where(s => !attachedIds.Contains(s.Id))
                    .OrderBy(s => s.Name)
                    .ToListAsync();

                model.AvailableTeachers = await GetTeacherOptionsAsync();

                return View(model);
            }

            // Attaches the selected subject to the class.
            classEntity.Subjects.Add(subject!);

            // Assigns a teacher to the subject if one was selected.
            if (model.TeacherId.HasValue && model.TeacherId.Value > 0)
            {
                subject!.TeacherId = model.TeacherId.Value;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Subject \"{subject!.Name}\" attached to {classEntity.Name} successfully!";

            return RedirectToAction(nameof(Details), new { id });
        }

        // Removes a subject from a class.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveSubject(int id, int subjectId)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Gets the class with its subjects.
            var classEntity = await _context.Classes
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classEntity == null)
                return NotFound();

            // Finds the subject that should be removed.
            var subject = classEntity.Subjects
                .FirstOrDefault(s => s.Id == subjectId);

            if (subject == null)
            {
                TempData["ErrorMessage"] =
                    "This subject is not attached to the class.";

                return RedirectToAction(nameof(Details), new { id });
            }

            var subjectName = subject.Name;

            // Removes timetable slots connected to this class and subject.
            var slots = await _context.Timetables
                .Where(t => t.ClassId == id && t.SubjectId == subjectId)
                .ToListAsync();

            _context.Timetables.RemoveRange(slots);

            // Removes the subject from the class and saves the changes.
            classEntity.Subjects.Remove(subject);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Subject \"{subjectName}\" removed from {classEntity.Name}.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // Displays the class deletion confirmation page.
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Gets the class with its students and subjects.
            var classEntity = await _context.Classes
                .AsNoTracking()
                .Include(c => c.Students)
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classEntity == null)
                return NotFound();

            return View(classEntity);
        }

        // Deletes a class after confirming that it can be safely removed.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            // Gets the class with its students and subjects.
            var classEntity = await _context.Classes
                .Include(c => c.Students)
                .Include(c => c.Subjects)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classEntity == null)
            {
                TempData["ErrorMessage"] = "Class not found.";
                return RedirectToAction(nameof(Index));
            }

            // Prevents deletion while students are still assigned to the class.
            if (classEntity.Students.Any())
            {
                TempData["ErrorMessage"] =
                    $"Cannot delete \"{classEntity.Name}\" - " +
                    $"{classEntity.Students.Count} student(s) are still assigned to it. " +
                    "Reassign them first.";

                return RedirectToAction(nameof(Delete), new { id });
            }

            // Removes timetable slots connected to the class.
            var slots = await _context.Timetables
                .Where(t => t.ClassId == id)
                .ToListAsync();

            _context.Timetables.RemoveRange(slots);

            // Removes the class-subject relationships.
            classEntity.Subjects.Clear();

            // Deletes the class and saves all changes.
            _context.Classes.Remove(classEntity);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Class \"{classEntity.Name}\" deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Gets all subjects sorted alphabetically.
        private List<Subject> GetAvailableSubjects()
        {
            return _context.Subjects
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToList();
        }

        // Gets teachers and their information for selection lists.
        private async Task<List<TeacherOptionItem>> GetTeacherOptionsAsync()
        {
            return await _context.Teachers
                .AsNoTracking()
                .Include(t => t.User)
                .OrderBy(t => t.User.FullName)
                .Select(t => new TeacherOptionItem
                {
                    Id = t.Id,
                    FullName = t.User.FullName,
                    Specialization = t.Specialization
                })
                .ToListAsync();
        }
    }
}

