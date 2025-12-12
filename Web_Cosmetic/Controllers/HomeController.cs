using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Web_Cosmetic.Models;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICosmeticServices _cosmeticServices;
        public HomeController(ILogger<HomeController> logger  )
        {
            _logger = logger;
            //_cosmeticServices = cosmeticServices;
        }

        public IActionResult Index()
        {

            return View();
        }
        [Route( "/about-us" )]
        public IActionResult AboutUs()
        {
            return View();
        }
        [Route("/blogs")]
        public IActionResult Bloger()
        {
            return View();
        }
        [Route("/contact-us")]
        public IActionResult ContactUs()
        {
            return View();
        }
        
        public IActionResult Privacy()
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
