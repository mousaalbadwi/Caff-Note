using System.ComponentModel.DataAnnotations;

namespace Caffe_Note.Models.ViewModels
{
    public class ReservationCreateVm
    {
        [Required] public string FullName { get; set; } = null!;
        [Required, Phone] public string Phone { get; set; } = null!;
        [EmailAddress] public string? Email { get; set; }

        [Range(1, 20)]
        public int Guests { get; set; } = 1;

        [Required, DataType(DataType.Date)]
        public DateTime Date { get; set; }

        // ⚠️ مهم: خليها string عشان نقبل 24h أو AM/PM ونحوّلها في الكنترولر
        [Required, Display(Name = "Time")]
        public string Time { get; set; } = "";

        [MaxLength(500)]
        public string? Message { get; set; }
    }
}
