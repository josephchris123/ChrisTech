using Microsoft.AspNetCore.Mvc;

namespace ChrisTech.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
