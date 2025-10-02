using System.Globalization;
using Caffe_Note.Data;
using Caffe_Note.Models;
using Caffe_Note.Models.ViewModels;
using Caffe_Note.Services;
using Microsoft.AspNetCore.Mvc;

namespace Caffe_Note.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly IEmailService _emailService;

        public ReservationController(ApplicationDbContext ctx, IEmailService emailService)
        {
            _ctx = ctx;
            _emailService = emailService;
        }

        // GET: /Reservation
        [HttpGet]
        public IActionResult Index()
        {
            var vm = new ReservationCreateVm
            {
                Date = DateTime.Today.AddDays(1),
                Time = DateTime.Now.AddHours(1).ToString("HH:mm"),
                Guests = 2
            };
            return View(vm);
        }

        // POST: /Reservation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationCreateVm vm)
        {
            if (!ModelState.IsValid)
                return View("Index", vm);

            // Parse time from string -> TimeSpan (accept 24h or AM/PM)
            if (!TryParseTime(vm.Time, out var timeSpan))
            {
                ModelState.AddModelError("Time", "Please enter a valid time (e.g., 22:00 or 10:00 PM).");
                return View("Index", vm);
            }

            var dateTime = vm.Date.Date + timeSpan;
            if (dateTime <= DateTime.Now)
            {
                ModelState.AddModelError(string.Empty, "Please choose a future date/time.");
                return View("Index", vm);
            }

            var entity = new Reservation
            {
                FullName = vm.FullName,
                Phone = vm.Phone,
                Email = vm.Email,
                Guests = vm.Guests,
                Date = vm.Date.Date,
                Time = timeSpan,
                Message = vm.Message,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _ctx.Reservations.Add(entity);
            await _ctx.SaveChangesAsync();

            // ===== إرسال إيميل تأكيد للحجز =====
            if (!string.IsNullOrWhiteSpace(vm.Email))
            {
                var subject = "Your Reservation is Submitted!";
                var htmlMessage = $"<p>Dear {vm.FullName},</p>" +
                                  $"<p>Your reservation on {vm.Date:yyyy-MM-dd} at {timeSpan:hh\\:mm} has been received and is currently pending confirmation.</p>" +
                                  "<p>Thank you for choosing Caffe Note!</p>";

                try
                {
                    await _emailService.SendEmailAsync(vm.Email, subject, htmlMessage);
                }
                catch
                {
                    // إذا فشل الإيميل لا نوقف العملية
                    TempData["err"] = "Reservation submitted but email could not be sent.";
                }
            }

            // SweetAlert / TempData
            TempData["ok"] = "Your reservation has been submitted. We’ll confirm shortly.";
            return RedirectToAction(nameof(Index));
        }

        // صفحة Thanks (اختياري)
        [HttpGet]
        public IActionResult Thanks() => View();

        // ===== Helpers =====
        private static bool TryParseTime(string input, out TimeSpan ts)
        {
            input = (input ?? string.Empty).Trim();
            ts = default;

            // 24h -> TimeSpan
            if (TimeSpan.TryParseExact(
                    input,
                    new[] { @"h\:mm", @"hh\:mm", @"H\:mm", @"HH\:mm" },
                    CultureInfo.InvariantCulture,
                    out ts))
                return true;

            // AM/PM -> DateTime -> TimeSpan
            var ampmFormats = new[] { "h:mm tt", "hh:mm tt", "h tt", "hh tt", "htt", "hmm tt", "hhmm tt" };
            if (DateTime.TryParseExact(input, ampmFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
                ts = dt.TimeOfDay;
                return true;
            }

            // محاولة أخيرة بثقافة النظام
            if (DateTime.TryParse(input, CultureInfo.CurrentCulture, DateTimeStyles.NoCurrentDateDefault, out dt))
            {
                ts = dt.TimeOfDay;
                return true;
            }

            return false;
        }
    }
}
