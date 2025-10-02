namespace Caffe_Note.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public int Guests { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string? Message { get; set; }
        public string Status { get; set; } = "Pending"; // Pending/Approved/Rejected
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
