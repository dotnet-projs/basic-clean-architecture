using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

// the route request is parsed, looks for the appropriate controller and then renders the appropriate view
namespace LeaveManagementSystem.Controllers
{
    // home is the index page typically
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // returns View with the corresponding view name: NameController
        // for every action defined inside your controller, you should have a matching view/folder with that name
        // HomeController has a Home folder with Index.cshtml
        public IActionResult Index()
        {
            return View();
        }

        // HomeController has a Home folder view with Privacy.cshtml
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
