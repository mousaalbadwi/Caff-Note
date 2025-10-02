namespace Caffe_Note.Models
{
    public class Testimonial
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = null!;
        public string? RoleOrTitle { get; set; }
        public string Content { get; set; } = null!;
        public int Rating { get; set; } = 5; // 1-5
        public string? ImagePath { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
