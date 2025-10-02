using System.ComponentModel.DataAnnotations;

namespace Caffe_Note.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string FullName { get; set; } = "";

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = "";

        [Required, StringLength(160)]
        public string Subject { get; set; } = "";

        [Required, StringLength(2000)]
        public string Message { get; set; } = "";

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
