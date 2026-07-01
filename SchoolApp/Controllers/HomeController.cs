using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SchoolApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace SchoolApp.Controllers
{
    public class HomeController : Controller
    {

       [HttpGet]
       [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
