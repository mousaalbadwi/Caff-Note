using Caffe_Note.Data;
using Caffe_Note.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public CategoriesController(ApplicationDbContext ctx) => _ctx = ctx;

        // Index Action: View all Categories
        public async Task<IActionResult> Index(string? q)
        {
            var query = _ctx.Categories.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(c => c.Name.Contains(q));
            var list = await query.OrderBy(c => c.Name).ToListAsync();
            ViewBag.Q = q;
            return View(list);
        }

        // Create Action (GET)
        public IActionResult Create() => View(new Category { IsActive = true });

        // Create Action (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.Categories.Add(model);
            await _ctx.SaveChangesAsync();
            TempData["Swal:Success"] = "Category created successfully.";  // Success Message
            return RedirectToAction(nameof(Index));
        }

        // Edit Action (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var c = await _ctx.Categories.FindAsync(id);
            if (c == null) { TempData["Swal:Error"] = "Category not found."; return RedirectToAction(nameof(Index)); }
            return View(c);
        }

        // Edit Action (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.Update(model);
            await _ctx.SaveChangesAsync();
            TempData["Swal:Success"] = "Category updated successfully.";  // Success Message
            return RedirectToAction(nameof(Index));
        }

        // Delete Action (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _ctx.Categories.Include(x => x.MenuItems).FirstOrDefaultAsync(x => x.Id == id);
            if (c == null)
            {
                TempData["Swal:Error"] = "Category not found.";  // Error Message
                return RedirectToAction(nameof(Index));
            }
            if (c.MenuItems.Any())
            {
                TempData["Swal:Error"] = "Cannot delete a category with items.";  // Error Message
                return RedirectToAction(nameof(Index));
            }
            _ctx.Categories.Remove(c);
            await _ctx.SaveChangesAsync();
            TempData["Swal:Success"] = "Category deleted successfully.";  // Success Message
            return RedirectToAction(nameof(Index));
        }
    }
}
