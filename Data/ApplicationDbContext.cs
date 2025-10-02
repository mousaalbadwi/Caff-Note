using Caffe_Note.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Testimonial> Testimonials => Set<Testimonial>();
        public DbSet<ContactMessage> ContactMessages { get; set; } = null!;
        public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>()
                   .HasIndex(x => x.Name);

            builder.Entity<MenuItem>()
       .Property(x => x.Price)
       .HasColumnType("decimal(10,2)");

        }



    }
}
