using Caffe_Note.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await ctx.Database.MigrateAsync();

            string[] roles = { "Admin", "Staff" };
            foreach (var r in roles)
                if (!await roleMgr.RoleExistsAsync(r))
                    await roleMgr.CreateAsync(new IdentityRole(r));

            // يفضّل وضعهم في User-Secrets 
            var adminEmail = "admin@caffenote.local";
            var adminPass = "Admin#12345";

            var admin = await userMgr.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var res = await userMgr.CreateAsync(admin, adminPass);
                if (res.Succeeded)
                    await userMgr.AddToRoleAsync(admin, "Admin");
            }

            if (!await ctx.Categories.AnyAsync())
            {
                ctx.Categories.AddRange(
                    new Category { Name = "Coffee" },
                    new Category { Name = "Tea" },
                    new Category { Name = "Snacks" }
                );
                await ctx.SaveChangesAsync();
            }
        }
    }
}
