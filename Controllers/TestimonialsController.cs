using Caffe_Note.Models;
using Microsoft.AspNetCore.Mvc;

namespace Caffe_Note.Controllers
{
    public class TestimonialsController : Controller
    {
        public IActionResult Index()
        {
            var testimonials = new[]
            {
                new TestimonialVm
                {
                    ClientName = "Ran abu hafize",
                    Profession = "Civil Engineer",
                    Feedback = "From the moment I stepped in, I knew this was a special place.The coffee is absolutely perfect. Every sip takes me to another level of satisfaction!",
                    ImagePath = "/img/testimonial-1.jpg"
                },
                new TestimonialVm
                {
                    ClientName = "Mousa Albadwi",
                    Profession = "Software Engineer",
                    Feedback = "I’ve tried countless coffee shops, but none compare to this one. The quality, the aroma, and the taste are unmatched.",
                    ImagePath = "/img/testimonial-2.jpg"
                },
                new TestimonialVm
                {
                    ClientName = "Lama Ahmad ",
                    Profession = "Doctor",
                    Feedback = "I can’t get enough of their fresh coffee beans and perfectly brewed coffee. It's not just a cup of coffee.",
                    ImagePath = "/img/testimonial-3.jpg"
                },
                new TestimonialVm
                {
                    ClientName = "Mohammed Iyad",
                    Profession = ".NET Developer",
                    Feedback = "What I love about this place is not only the amazing coffee but also the cozy vibe. It’s the perfect spot to rilax!",
                    ImagePath = "/img/testimonial-4.jpg"
                }
            };

            return View(testimonials);
        }
    }

    public class TestimonialVm
    {
        public string ClientName { get; set; }
        public string Profession { get; set; }
        public string Feedback { get; set; }
        public string ImagePath { get; set; }
    }
}
