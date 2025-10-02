namespace Caffe_Note.Areas.Admin.Views.Dashboard
{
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
        public List<Caffe_Note.Models.Reservation> Last5Reservations { get; set; } = new();
        public List<Caffe_Note.Models.ContactMessage> Last5Messages { get; set; } = new();

        // Chart (أسبوع أخير)
        public List<string> WeekLabels { get; set; } = new();   // "Mon", "Tue", ...
        public List<int> WeekValues { get; set; } = new();      // counts per day
        public List<int> StatusPie { get; set; } = new();       // Pending/Approved/Rejected
    }
}
