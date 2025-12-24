using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Controllers
{
    public class HomeController : Controller
    {
         private readonly IConfiguration _config;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IConfiguration config)
        {
            _config = config;
        }


        public IActionResult Index()
        {

            return View();
        }
    }
}
