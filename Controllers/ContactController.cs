using Caffe_Note.Data;
using Caffe_Note.Models;
using Caffe_Note.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Caffe_Note.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public ContactController(ApplicationDbContext ctx) => _ctx = ctx;

        [HttpGet]
        public IActionResult Index() => View(new ContactCreateVm());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContactCreateVm vm)
        {
            if (!ModelState.IsValid)
                return View("Index", vm);

            var entity = new ContactMessage
            {
                FullName = vm.FullName,
                Email = vm.Email,
                Subject = vm.Subject,
                Message = vm.Message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            _ctx.ContactMessages.Add(entity);
            await _ctx.SaveChangesAsync();

            TempData["ok"] = "Thanks for reaching out! We’ll get back to you soon.";
            return RedirectToAction(nameof(Index));
        }
    }
}
