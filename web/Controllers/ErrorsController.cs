using Microsoft.AspNetCore.Mvc;

namespace web.Controllers
{
    public class ErrorsController : Controller
    {
        public IActionResult _500InternalServerError()
        {
            return View();
        }
        public IActionResult _503ServiceUnavailable()
        {
            return View();
        }
    }
}

