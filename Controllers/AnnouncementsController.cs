using Microsoft.AspNetCore.Mvc;
using School_Management_System.Data;
using School_Management_System.Models;

namespace School_Management_System.Controllers
{
    public class AnnouncementsController : Controller
    {
        // Database Context للوصول لجدول Announcements
        private readonly ApplicationDbContext _context;

        // Constructor Injection لحقن الـ DbContext
        public AnnouncementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =====================================
        // Helper Method للتحقق أن المستخدم Admin
        // =====================================
        private bool IsAdmin()
        {
            // جلب Role من Session
            var role = HttpContext.Session.GetString("UserRole");

            // التأكد أن المستخدم Admin
            return role != null &&
                   role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        }

        // =====================================
        // LIST ALL ANNOUNCEMENTS
        // =====================================
        public IActionResult Index(string searchTerm)
        {
            // منع أي مستخدم غير Admin
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            // تجهيز Query على جدول Announcements
            var announcements = _context.Announcements.AsQueryable();

            // تطبيق البحث إذا أدخل المستخدم كلمة بحث
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                announcements = announcements.Where(a =>
                    a.Title.Contains(searchTerm) ||
                    a.Content.Contains(searchTerm) ||
                    a.Category.Contains(searchTerm));
            }

            // ترتيب الإعلانات من الأحدث للأقدم
            var result = announcements
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            // إرسال قيمة البحث للواجهة
            ViewBag.SearchTerm = searchTerm;

            // إرسال البيانات للـ View
            return View(result);
        }

        // =====================================
        // SHOW ANNOUNCEMENT DETAILS
        // =====================================
        [HttpGet]
        public IActionResult Details(int id)
        {
            // السماح فقط للـ Admin
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            // البحث عن الإعلان بواسطة Id
            var announcement = _context.Announcements
                .FirstOrDefault(a => a.Id == id);

            // إذا لم يتم العثور عليه
            if (announcement == null)
                return NotFound();

            // عرض بيانات الإعلان
            return View(announcement);
        }

        // =====================================
        // OPEN CREATE PAGE
        // =====================================
        [HttpGet]
        public IActionResult Create()
        {
            // السماح فقط للـ Admin
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            // فتح صفحة إنشاء إعلان جديد
            return View();
        }

        // =====================================
        // SAVE NEW ANNOUNCEMENT
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Announcement announcement)
        {
            // السماح فقط للـ Admin
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            // التحقق من صحة البيانات المدخلة
            if (!ModelState.IsValid)
                return View(announcement);

            // حفظ تاريخ الإنشاء الحالي
            announcement.CreatedAt = DateTime.Now;

            // إضافة الإعلان لقاعدة البيانات
            _context.Announcements.Add(announcement);

            // حفظ التغييرات
            _context.SaveChanges();

            // الرجوع لقائمة الإعلانات
            return RedirectToAction(nameof(Index));
        }

        // =====================================
        // OPEN EDIT PAGE
        // =====================================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // السماح فقط للـ Admin
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            // جلب الإعلان المطلوب تعديله
            var announcement = _context.Announcements
                .FirstOrDefault(a => a.Id == id);

            // التأكد أنه موجود
            if (announcement == null)
                return NotFound();

            // إرسال البيانات للفورم
            return View(announcement);
        }

        // =====================================
        // UPDATE ANNOUNCEMENT
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Announcement announcement)
        {
            // السماح فقط للـ Admin
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            // التأكد أن الـ Id صحيح
            if (id != announcement.Id)
                return NotFound();

            // التحقق من صحة البيانات
            if (!ModelState.IsValid)
                return View(announcement);

            // تحديث بيانات الإعلان
            _context.Announcements.Update(announcement);

            // حفظ التعديلات
            _context.SaveChanges();

            // العودة لقائمة الإعلانات
            return RedirectToAction(nameof(Index));
        }

        // =====================================
        // DELETE ANNOUNCEMENT
        // =====================================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            // السماح فقط للـ Admin
            if (!IsAdmin())
            {
                return RedirectToAction("Index", "Home");
            }

            // البحث عن الإعلان المطلوب حذفه
            var announcement = _context.Announcements
                .FirstOrDefault(a => a.Id == id);

            // إذا لم يتم العثور عليه
            if (announcement == null)
                return NotFound();

            // حذف الإعلان من قاعدة البيانات
            _context.Announcements.Remove(announcement);

            // حفظ التغييرات
            _context.SaveChanges();

            // الرجوع لقائمة الإعلانات
            return RedirectToAction(nameof(Index));
        }
    }
}