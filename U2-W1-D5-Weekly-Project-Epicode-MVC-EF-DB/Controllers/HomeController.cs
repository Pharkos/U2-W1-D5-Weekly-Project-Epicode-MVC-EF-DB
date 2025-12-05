using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

       
    }
}
