using Caffe_Note.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public MenuController(ApplicationDbContext ctx) => _ctx = ctx;

        // /Menu?category=Hot%20Coffee&q=latte
        public async Task<IActionResult> Index(string? category, string? q)
        {
            var categories = await _ctx.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new MenuCategoryVm
                {
                    Id = c.Id,
                    Name = c.Name!,
                    Items = c.MenuItems
                        .Where(mi => mi.IsActive)
                        .Select(mi => new MenuItemVm
                        {
                            Id = mi.Id,
                            Name = mi.Name!,
                            Description = mi.Description,
                            Price = mi.Price,
                            ImagePath = mi.ImagePath
                        }).ToList()
                }).ToListAsync();

            if (!string.IsNullOrWhiteSpace(category))
                categories = categories.Where(c => string.Equals(c.Name, category, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var qq = q.Trim();
                foreach (var c in categories)
                {
                    c.Items = c.Items.Where(i =>
                        i.Name.Contains(qq, StringComparison.OrdinalIgnoreCase) ||
                        (i.Description?.Contains(qq, StringComparison.OrdinalIgnoreCase) ?? false)
                    ).ToList();
                }
                categories = categories.Where(c => c.Items.Any()).ToList();
            }

            var vm = new MenuPageVm
            {
                SelectedCategory = category,
                Q = q,
                Categories = categories
            };

            return View(vm);
        }
    }

    // VMs
    public class MenuPageVm
    {
        public string? SelectedCategory { get; set; }
        public string? Q { get; set; }
        public List<MenuCategoryVm> Categories { get; set; } = new();
    }

    public class MenuCategoryVm
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<MenuItemVm> Items { get; set; } = new();
    }

    public class MenuItemVm
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
    }
}
