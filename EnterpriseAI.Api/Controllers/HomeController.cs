using Microsoft.AspNetCore.Mvc;

namespace EnterpriseAI.Api.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
