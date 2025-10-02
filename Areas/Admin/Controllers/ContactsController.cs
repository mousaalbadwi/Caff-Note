using Caffe_Note.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ContactsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public ContactsController(ApplicationDbContext ctx) => _ctx = ctx;

        // Index Action: Display messages
        public async Task<IActionResult> Index(string? q, bool? unread, int page = 1)
        {
            const int pageSize = 6;

            var query = _ctx.ContactMessages
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.FullName.Contains(q) || x.Email.Contains(q) || x.Subject.Contains(q));

            if (unread == true)
                query = query.Where(x => !x.IsRead);

            var totalItems = await query.CountAsync();
            var messages = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.Q = q;
            ViewBag.Unread = unread == true;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(messages);
        }

        // Details Action: View a single message
        public async Task<IActionResult> Details(int id)
        {
            var msg = await _ctx.ContactMessages.FindAsync(id);
            if (msg == null)
            {
                TempData["Swal:Error"] = "Message not found.";  // Error message
                return RedirectToAction(nameof(Index));
            }

            if (!msg.IsRead)
            {
                msg.IsRead = true;
                await _ctx.SaveChangesAsync();
                TempData["Swal:Success"] = "Message marked as read.";  // Success message
            }

            return View(msg);
        }

        // Delete Action: Delete message
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? returnUrl = null)
        {
            var msg = await _ctx.ContactMessages.FindAsync(id);
            if (msg == null)
            {
                TempData["Swal:Error"] = "Message not found.";  // Error message
                return RedirectToAction(nameof(Index));
            }

            _ctx.ContactMessages.Remove(msg);
            await _ctx.SaveChangesAsync();

            TempData["Swal:Success"] = "Message deleted successfully.";  // Success message
            if (!string.IsNullOrWhiteSpace(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }

        // Toggle read/unread status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleRead(int id, string? returnUrl = null)
        {
            var msg = await _ctx.ContactMessages.FindAsync(id);
            if (msg == null)
            {
                TempData["Swal:Error"] = "Message not found.";  // Error message
                return RedirectToAction(nameof(Index));
            }

            msg.IsRead = !msg.IsRead;
            await _ctx.SaveChangesAsync();

            TempData["Swal:Success"] = msg.IsRead ? "Marked as read." : "Marked as unread.";  // Success message
            if (!string.IsNullOrWhiteSpace(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
