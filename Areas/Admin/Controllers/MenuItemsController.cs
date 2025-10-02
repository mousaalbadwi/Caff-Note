using Caffe_Note.Data;
using Caffe_Note.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace Caffe_Note.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MenuItemsController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly IWebHostEnvironment _env;

        public MenuItemsController(ApplicationDbContext ctx, IWebHostEnvironment env)
        {
            _ctx = ctx;
            _env = env;
        }

        // Index Action: Display menu items
        public async Task<IActionResult> Index(string? q, int? categoryId)
        {
            var query = _ctx.MenuItems.Include(m => m.Category).AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(m => m.Name.Contains(q) || (m.Description ?? "").Contains(q));
            if (categoryId is int cid)
                query = query.Where(m => m.CategoryId == cid);

            ViewBag.Categories = new SelectList(await _ctx.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId);
            ViewBag.Q = q;

            var list = await query.OrderBy(m => m.Category!.Name).ThenBy(m => m.Name).ToListAsync();
            return View(list);
        }

        // Create Action (GET)
        public async Task<IActionResult> Create()
        {
            await FillCategories();
            return View(new MenuItem { IsActive = true });
        }

        // Create Action (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItem model, IFormFile? image)
        {
            if (!await ValidateCategory(model.CategoryId))
                ModelState.AddModelError(nameof(MenuItem.CategoryId), "Category not found.");

            if (!ModelState.IsValid)
            {
                await FillCategories(model.CategoryId);
                return View(model);
            }

            if (image is not null && image.Length > 0)
                model.ImagePath = await SaveImage(image);

            _ctx.MenuItems.Add(model);
            await _ctx.SaveChangesAsync();

            TempData["Swal:Success"] = "Menu item created successfully.";  // Success Message
            return RedirectToAction(nameof(Index));
        }

        // Edit Action (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _ctx.MenuItems.FindAsync(id);
            if (item == null)
            {
                TempData["Swal:Error"] = "Menu item not found.";  // Error Message
                return RedirectToAction(nameof(Index));
            }
            await FillCategories(item.CategoryId);
            return View(item);
        }

        // Edit Action (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MenuItem model, IFormFile? image, bool removeImage = false)
        {
            if (!await ValidateCategory(model.CategoryId))
                ModelState.AddModelError(nameof(MenuItem.CategoryId), "Category not found.");

            if (!ModelState.IsValid)
            {
                await FillCategories(model.CategoryId);
                return View(model);
            }

            var dbItem = await _ctx.MenuItems.FindAsync(model.Id);
            if (dbItem == null)
            {
                TempData["Swal:Error"] = "Menu item not found.";  // Error Message
                return RedirectToAction(nameof(Index));
            }

            dbItem.Name = model.Name;
            dbItem.Description = model.Description;
            dbItem.Price = model.Price;
            dbItem.IsActive = model.IsActive;
            dbItem.IsFeatured = model.IsFeatured;
            dbItem.CategoryId = model.CategoryId;

            if (removeImage)
                dbItem.ImagePath = null;

            if (image is not null && image.Length > 0)
                dbItem.ImagePath = await SaveImage(image);

            await _ctx.SaveChangesAsync();

            TempData["Swal:Success"] = "Menu item updated successfully.";  // Success Message
            return RedirectToAction(nameof(Index));
        }

        // Delete Action (POST)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _ctx.MenuItems.FindAsync(id);
            if (item == null)
            {
                TempData["Swal:Error"] = "Item not found.";  // Error Message
                return RedirectToAction(nameof(Index));
            }

            _ctx.MenuItems.Remove(item);
            await _ctx.SaveChangesAsync();

            TempData["Swal:Success"] = "Menu item deleted successfully.";  // Success Message
            return RedirectToAction(nameof(Index));
        }

        // Helpers
        private async Task<bool> ValidateCategory(int categoryId)
            => await _ctx.Categories.AnyAsync(c => c.Id == categoryId);

        private async Task FillCategories(int? selected = null)
        {
            var cats = await _ctx.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            ViewBag.Categories = new SelectList(cats, "Id", "Name", selected);
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "img");
            Directory.CreateDirectory(folder);
            var name = $"menu_{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine(folder, name);
            using (var fs = System.IO.File.Create(path))
                await file.CopyToAsync(fs);
            // مسار للعرض
            return $"/img/{name}";
        }
    }
}
