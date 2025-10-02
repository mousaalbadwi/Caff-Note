using Caffe_Note.Data;
using Caffe_Note.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly IEmailService _emailService;

        public ReservationsController(ApplicationDbContext ctx, IEmailService emailService)
        {
            _ctx = ctx;
            _emailService = emailService;
        }

        // Index Action: Display list of reservations with filters
        public async Task<IActionResult> Index(string? status, string? q)
        {
            var query = _ctx.Reservations.AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(r => r.Status == status);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(r =>
                    r.FullName.Contains(q) || (r.Email != null && r.Email.Contains(q)) || r.Phone.Contains(q));

            // Order by Pending first and then by CreatedAt (Descending)
            query = query
                .OrderBy(r => r.Status != "Pending") // Pending = false (first)
                .ThenByDescending(r => r.CreatedAt);

            var list = await query.ToListAsync();
            ViewBag.Status = status;
            ViewBag.Q = q;
            return View(list);
        }

        // Details Action: View a single reservation details
        public async Task<IActionResult> Details(int id)
        {
            var r = await _ctx.Reservations.FindAsync(id);
            if (r == null) return NotFound();

            return View(r);
        }

        // Update Reservation Status Action (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string to)
        {
            var r = await _ctx.Reservations.FindAsync(id);
            if (r == null) return NotFound();

            var allowed = new[] { "Pending", "Approved", "Rejected" };
            if (!allowed.Contains(to)) return BadRequest("Invalid status");

            r.Status = to;
            await _ctx.SaveChangesAsync();

            // إرسال إيميل تلقائي إذا Approved أو Rejected
            if (!string.IsNullOrWhiteSpace(r.Email) && (to == "Approved" || to == "Rejected"))
            {
                var subject = to == "Approved" ? "Your Reservation is Confirmed!" : "Your Reservation was Rejected";
                var statusText = to == "Approved" ? "confirmed" : "rejected";

                var htmlMessage = $"<p>Dear {r.FullName},</p>" +
                                  $"<p>Your reservation on {r.Date:yyyy-MM-dd} at {r.Time:hh\\:mm} has been <strong>{statusText}</strong>.</p>" +
                                  "<p>Thank you for choosing Caffe Note!</p>";

                try
                {
                    await _emailService.SendEmailAsync(r.Email, subject, htmlMessage);
                }
                catch
                {
                    TempData["Swal:Error"] = $"Reservation #{id} status updated to {to}, but email could not be sent.";
                }
            }

            TempData["Swal:Success"] = $"Reservation #{id} → {to}";  // Success message
            return RedirectToAction(nameof(Index));
        }

        // Delete Reservation Action (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _ctx.Reservations.FindAsync(id);
            if (r == null) return NotFound();

            _ctx.Reservations.Remove(r);
            await _ctx.SaveChangesAsync();

            TempData["Swal:Success"] = $"Reservation #{id} deleted";  // Success message
            return RedirectToAction(nameof(Index));
        }
    }
}
