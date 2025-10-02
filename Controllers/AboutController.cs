using Microsoft.AspNetCore.Mvc;

namespace Caffe_Note.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
