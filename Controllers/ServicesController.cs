using Caffe_Note.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Caffe_Note.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _ctx;

        public ServicesController(ApplicationDbContext ctx) => _ctx = ctx;

        public IActionResult Index()
        {
            var services = new[]
            {
                new ServiceVm
                {
                    Icon = "fa-truck",
                    Title = "Fastest Door Delivery",
                    Description = "We prioritize speed and efficiency! Enjoy your favorite coffee delivered straight to your doorstep within minutes, ensuring you never have to leave the comfort of your home to enjoy a perfect cup.",
                    Image = "/img/service-1.jpg"
                },
                new ServiceVm
                {
                    Icon = "fa-coffee",
                    Title = "Fresh Coffee Beans",
                    Description = "Our coffee beans are sourced from the finest farms, roasted to perfection, and ground fresh for each cup. Taste the difference with every sip, knowing you're enjoying the freshest coffee possible.",
                    Image = "/img/service-2.jpg"
                },
                new ServiceVm
                {
                    Icon = "fa-award",
                    Title = "Best Quality Coffee",
                    Description = "We believe in quality above all else. Our coffee is brewed with the highest quality beans, offering a rich, smooth, and aromatic experience that will satisfy even the most discerning coffee lovers.",
                    Image = "/img/service-3.jpg"
                },
                new ServiceVm
                {
                    Icon = "fa-table",
                    Title = "Online Table Booking",
                    Description = "Skip the wait by reserving your table online! With just a few clicks, you can book a spot to enjoy your coffee in our cozy café, making your visit seamless and stress-free.",
                    Image = "/img/service-4.jpg"
                }
            };

            return View(services);
        }
    }

    public class ServiceVm
    {
        public string Icon { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Image { get; set; } = "";
    }
}
