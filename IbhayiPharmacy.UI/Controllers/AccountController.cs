using Microsoft.AspNetCore.Mvc;

namespace IbhayiPharmacy.UI.Controllers
{
    public class AccountController : Controller
    {
        public AccountController()
        {

        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult LoginRegister()
        {
            return View();
        }
    }
}
