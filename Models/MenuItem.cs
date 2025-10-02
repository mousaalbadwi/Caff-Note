using Microsoft.EntityFrameworkCore;

namespace Caffe_Note.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Precision(18, 2)]
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; } = true;

        // FK
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
