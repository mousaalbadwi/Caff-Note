using System.ComponentModel.DataAnnotations;

namespace Caffe_Note.Models.ViewModels
{
    public class ContactCreateVm
    {
        [Required, StringLength(120)]
        public string FullName { get; set; } = "";

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = "";

        [Required, StringLength(160)]
        public string Subject { get; set; } = "";

        [Required, StringLength(2000)]
        public string Message { get; set; } = "";
    }
}
