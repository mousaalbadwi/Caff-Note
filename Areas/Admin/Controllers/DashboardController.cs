using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Caffe_Note.Data;
using Caffe_Note.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public DashboardController(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index(string? q = null)
        {
            var today = DateTime.UtcNow.Date;

            // Cards
            var reservationsToday = await _ctx.Reservations
                .CountAsync(r => r.CreatedAt.Date == today);

            var reservationsTotal = await _ctx.Reservations.CountAsync();

            var pending = await _ctx.Reservations.CountAsync(r => r.Status == "Pending");
            var approved = await _ctx.Reservations.CountAsync(r => r.Status == "Approved");
            var rejected = await _ctx.Reservations.CountAsync(r => r.Status == "Rejected");

            var newMsgs = await _ctx.ContactMessages.CountAsync(m => !m.IsRead);

            // Tables (latest 5)
            var last5Reservations = await _ctx.Reservations
                .OrderByDescending(r => r.CreatedAt)
                .Take(5).ToListAsync();

            var last5Messages = await _ctx.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .Take(5).ToListAsync();

            // Weekly chart (last 7 days)
            var start = today.AddDays(-6);
            var raw = await _ctx.Reservations
                .Where(r => r.CreatedAt.Date >= start && r.CreatedAt.Date <= today)
                .GroupBy(r => r.CreatedAt.Date)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToListAsync();

            var labels = Enumerable.Range(0, 7).Select(i => start.AddDays(i)).ToList();
            var values = labels.Select(d => raw.FirstOrDefault(x => x.Day == d)?.Count ?? 0).ToList();

            var vm = new DashboardVm
            {
                ReservationsToday = reservationsToday,
                ReservationsTotal = reservationsTotal,
                PendingCount = pending,
                ApprovedCount = approved,
                RejectedCount = rejected,
                NewMessagesCount = newMsgs,

                Last5Reservations = last5Reservations,
                Last5Messages = last5Messages,

                WeekLabels = labels.Select(d => d.ToString("ddd")).ToList(),
                WeekValues = values,
                StatusPie = new List<int> { pending, approved, rejected }
            };

            // لعرض البادج في الـTopbar
            ViewBag.NewMessagesCount = newMsgs;
            return View(vm);
        }

        // صفحة إعدادات بسيطة لاحقاً (اختياري)
        public IActionResult Settings() => View();
    }

    // -------- ViewModel ----------
    public class DashboardVm
    {
        // Cards
        public int ReservationsToday { get; set; }
        public int ReservationsTotal { get; set; }
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int NewMessagesCount { get; set; }

        // Tables
        public List<Reservation> Last5Reservations { get; set; } = new();
        public List<ContactMessage> Last5Messages { get; set; } = new();

        // Charts
        public List<string> WeekLabels { get; set; } = new();   // Mon..Sun
        public List<int> WeekValues { get; set; } = new();
        public List<int> StatusPie { get; set; } = new();      // Pending/Approved/Rejected
    }
}
